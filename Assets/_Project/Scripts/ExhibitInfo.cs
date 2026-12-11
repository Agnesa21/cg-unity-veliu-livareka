using UnityEngine;

/// Put this on any object the visitor can click to learn about it.
public class ExhibitInfo : MonoBehaviour
{
    public string title = "Exhibit name";
    [TextArea(3, 6)] public string description = "Description of the exhibit.";
}
