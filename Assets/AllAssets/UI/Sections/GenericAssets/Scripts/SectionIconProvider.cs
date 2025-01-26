using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SectionIconMapper
{
    public Sprite SectionIcon;
    public SectionType SectionType;
}

[CreateAssetMenu(fileName = "SectionIconProvider", menuName = "Scriptable Objects/SectionIconProvider")]
public class SectionIconProvider : ScriptableObject
{
    [SerializeField]
    private List<SectionIconMapper> _sections;

    public Sprite GetSectionIcon(SectionType sectionType)
    {
        foreach (SectionIconMapper mapper in _sections)
        {
            if (mapper.SectionType == sectionType)
            {
                return mapper.SectionIcon;
            }
        }

        throw new ArgumentException($"There was no section prefab with type '{sectionType}' in SectionViewProvider");
    }
}
