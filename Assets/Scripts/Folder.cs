using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class Folder : MonoBehaviour
{
    public List<Folder> children = new List<Folder>();
    public Folder parent;
    public int id;
    public int depth;
    public TextMeshProUGUI nameText;
    public string folderName;
    public BattleManager bm;
    public bool containsKill;
    public GameObject kill;
    public void InitButton()
    {
        gameObject.GetComponent<Button>().onClick.AddListener(() => ActivateFile());
    }
    public void ActivateFile()
    {
        bm.GoToFile(id, false);
    }
}
