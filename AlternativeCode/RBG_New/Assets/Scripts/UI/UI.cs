using UnityEngine;

public class UI : MonoBehaviour
{
    public UI_SkillToolTip skillToolTip;
    public UI_SkillTree skillTree;
    private bool isSkillTreeOpen = false;

    private void Awake()
    {
        skillToolTip = GetComponentInChildren<UI_SkillToolTip>();
        skillTree = GetComponentInChildren<UI_SkillTree>(true);
    }

    public void ToggleSkillTreeUI()
    {
        isSkillTreeOpen = !isSkillTreeOpen;
        skillTree.gameObject.SetActive(isSkillTreeOpen);
        skillToolTip.ShowToolTip(false, null);
    }
}
