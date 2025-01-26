using System.Collections.Generic;
using System;
using UnityEngine;


[CreateAssetMenu(fileName = "SectionContentTemplateProvider", menuName = "Scriptable Objects/SectionContentTemplateProvider")]
public class SectionContentTemplateProvider : ScriptableObject
{
    [Serializable]
    private class SectionContentMapper
    {
        public GameObject SectionContentTemplate;
        public SectionType SectionType;
    }

    [SerializeField]
    private List<SectionContentMapper> _sections;

    public GameObject GetSectionContentTemplate(SectionType sectionType)
    {
        foreach (SectionContentMapper mapper in _sections)
        {
            if (mapper.SectionType == sectionType)
            {
                return mapper.SectionContentTemplate;
            }
        }

        throw new ArgumentException($"There was no content prefab with type '{sectionType}' in SectionContentTemplateProvider");
    }
}
