using UnityEngine;

public class UI : MonoBehaviour
{
    public static UI instance;

    public UI_SkillToolTip skillToolTip;
    public UI_SkillTree skillTree;

    public UI_FadeScreen fadeScreen {  get; private set; }

    private bool isSkillTreeOpen = false;

    private void Awake()
    {
        instance = this;
        skillToolTip = GetComponentInChildren<UI_SkillToolTip>();
        skillTree = GetComponentInChildren<UI_SkillTree>(true);
        fadeScreen = GetComponentInChildren<UI_FadeScreen>(true);
    }

    public void ToggleSkillTreeUI()
    {
        skillTree.transform.SetAsLastSibling();
       
        fadeScreen.transform.SetAsLastSibling();
        
        isSkillTreeOpen = !isSkillTreeOpen;
        skillTree.gameObject.SetActive(isSkillTreeOpen);
        skillToolTip.ShowToolTip(false, null);

    }
}
