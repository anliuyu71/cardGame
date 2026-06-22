using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;

public class CardItem : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IBeginDragHandler,IDragHandler,IEndDragHandler
{
    public Dictionary<string, string> data;//卡牌信息
    //添加这个变量来区分是否可以交互
    public bool isInteractable = true;
    public void Init(Dictionary<string,string> data)
    {
        this.data = data;
    }
    private int index;

    private Vector3 originPos;

    Text useTxt;


    //鼠标进入
    public void OnPointerEnter(PointerEventData eventData)
    {
        //检查是否可以交互
        if (!isInteractable)
            return;

        originPos = transform.localPosition;

        transform.DOScale(1.5f, 0.25f);
        transform.DOLocalMoveY(originPos.y + 150, 0.25f); // 向上移动150

        index = transform.GetSiblingIndex();
        transform.SetAsLastSibling();

        transform.Find("bg").GetComponent<Image>().material.SetColor("_lineColor", Color.yellow);
        transform.Find("bg").GetComponent<Image>().material.SetFloat("_lineWidth", 10);
    }
    //鼠标离开
    public void OnPointerExit(PointerEventData eventData)
    {
        //检查是否可以交互
        if (!isInteractable)
            return;

        transform.DOScale(1, 0.25f);
        transform.DOLocalMove(originPos, 0.25f); // 回到原位

        transform.SetSiblingIndex(index);

        transform.Find("bg").GetComponent<Image>().material.SetColor("_lineColor", Color.black);
        transform.Find("bg").GetComponent<Image>().material.SetFloat("_lineWidth", 1);
    }

    private void Start()
    {
        //后续要加上消耗的资源类型
        // Id	Name	Script	Type	Des	BgIcon	Icon	Expend	Arg0	Effects	EnergyColor
        //唯一的标识（不能重复）	名称 卡牌添加的脚本 卡牌类型的Id 描述  卡牌的背景图资源路径 图标资源的路径 消耗的费用 属性值 特效  能量颜色
        transform.Find("bg").GetComponent<Image>().sprite = Resources.Load<Sprite>(data["BgIcon"]);
        transform.Find("bg/icon").GetComponent<Image>().sprite = Resources.Load<Sprite>(data["Icon"]);
        transform.Find("bg/msgTxt").GetComponent<Text>().text = string.Format(data["Des"], data["Arg0"]);   
        transform.Find("bg/nameTxt").GetComponent<Text>().text = data["Name"];
        useTxt = transform.Find("bg/useTxt").GetComponent<Text>();
        useTxt.text = data["Expend"];     
        transform.Find("bg/Text").GetComponent<Text>().text = GameConfigManager.Instance.GetCardTypeById(data["Type"])["Name"];

        int energyColor = int.Parse(data["EnergyColor"]);
        switch(energyColor)
            {
            case 0: // 无色
                useTxt.color = Color.white;
                break;
            case 1: // 红
                useTxt.color = Color.red;
                break;
            case 2: // 蓝
                useTxt.color = Color.blue;
                break;
            case 3: // 绿
                useTxt.color = Color.green;
                break;
        }

        //设置bg背景image的外边框材质 
        transform.Find("bg").GetComponent<Image>().material = Instantiate(Resources.Load<Material>("Mats/outline"));

    }
    void Update()
    {
        useTxt.text = GetCost().ToString();
    }
    Vector2 initPos;//拖拽开始时记录卡牌位置
    //开始拖拽
    
    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        //检查是否可以交互
        if (!isInteractable)
            return;

        initPos = transform.GetComponent<RectTransform>().anchoredPosition;

        //播放声音
        AudioManager.Instance.PlayEffect("Cards/draw");
    }
    //拖拽中
    public virtual void OnDrag(PointerEventData eventData)
    {
        //检查是否可以交互
        if (!isInteractable)
            return;

        Vector2 pos;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform.parent.GetComponent<RectTransform>(),
            eventData.position,
            eventData.pressEventCamera,
            out pos
            ))
        {
            transform.GetComponent<RectTransform>().anchoredPosition = pos;
        }
    }
    //结束拖拽
    public virtual void OnEndDrag(PointerEventData eventData)
    {
        //检查是否可以交互
        if (!isInteractable)
            return;

        transform.GetComponent<RectTransform>().anchoredPosition = initPos;
        transform.SetSiblingIndex(index);
    }

    //获取当前卡费用
    public virtual int GetCost()
    {
        return int.Parse(data["Expend"]);
    }
    //尝试使用卡牌
    public virtual bool TryUse()
    {
        //卡牌需要的费用，之后要添加卡牌需要的费用类型
        int cost = GetCost();
        int energyColor = int.Parse(data["EnergyColor"]);

        bool isEnough = false;

        switch (energyColor)
        {
            case 0: // 无色 / 通用能量
                isEnough = FightManager.Instance.CurPowerCount >= cost;
                break;

            case 1: // 红
                isEnough = FightManager.Instance.CurPowerCount_red >= cost;
                break;

            case 2: // 蓝
                isEnough = FightManager.Instance.CurPowerCount_blue >= cost;
                break;

            case 3: // 绿
                isEnough = FightManager.Instance.CurPowerCount_green >= cost;
                break;
        }
        if(!isEnough)
        {
            AudioManager.Instance.PlayEffect("Effect/lose");
            UIManager.Instance.ShowTip("对应能量不足", Color.red);
            return false;
        }

        //if (cost>FightManager.Instance.CurPowerCount)
        //{
        //    //费用不足  
        //    AudioManager.Instance.PlayEffect("Effect/lose");//使用失败

        //    //提示
        //    UIManager.Instance.ShowTip("费用不足", Color.red);
        //    return false;
        //}

        else
        {
            //扣除能量
            switch (energyColor)
            {
                case 0:
                    FightManager.Instance.CurPowerCount -= cost;
                    break;
                case 1:
                    FightManager.Instance.CurPowerCount_red -= cost;
                    break;
                case 2:
                    FightManager.Instance.CurPowerCount_blue -= cost;
                    break;
                case 3:
                    FightManager.Instance.CurPowerCount_green -= cost;
                    break;
            }
            UIManager.Instance.GetUI<FightUI>("FightUI").UpdatePower();
            ////减少费用
            //FightManager.Instance.CurPowerCount  -= cost;
            ////更新能量显示,刷新能量文本
            //UIManager.Instance.GetUI<FightUI>("FightUI").UpdatePower();

            //使用的卡牌删除
            UIManager.Instance.GetUI<FightUI>("FightUI").RemoveCard(this);
            return true;
        }
    }

    // 创建卡牌使用后的特效
    public void PlayEffect(Vector3 pos)
    {
        GameObject effectObj = Instantiate(Resources.Load(data["Effects"])) as GameObject;
        effectObj.transform.position = pos;
        Destroy(effectObj ,2);
    }
}
