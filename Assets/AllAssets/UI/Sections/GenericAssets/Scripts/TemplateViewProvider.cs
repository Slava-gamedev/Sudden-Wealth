using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TemplateViewMapper
{
    public GameObject SectionPrefab;
    public TemplateType SectionType;
}

[CreateAssetMenu(fileName = "TemplateViewProvider", menuName = "Scriptable Objects/TemplateViewProvider")]
public class TemplateViewProvider : ScriptableObject
{
    [SerializeField]
    private List<TemplateViewMapper> _sections;

    public GameObject GetTemplatePrefab(TemplateType sectionType)
    {
        foreach (TemplateViewMapper mapper in _sections)
        {
            if (mapper.SectionType == sectionType)
            {
                return mapper.SectionPrefab;
            }
        }

        throw new ArgumentException($"There was no section prefab with type '{sectionType}' in TemplateViewProvider");
    }
}
