using System.Linq;
using UnityEditor;
using UnityEngine;

// ChapterData 인스펙터: 챕터별로 스폰 허용할 몬스터를 체크박스로 선택
[CustomEditor(typeof(ChapterData))]
public class ChapterDataEditor : Editor
{
    MonsterData[] allMonsters;

    void OnEnable()
    {
        allMonsters = Resources.LoadAll<MonsterData>("Data/Monsters")
            .Where(m => m.myRank != MonsterRank.Box)
            .OrderBy(m => m.enemyID)
            .ToArray();
    }

    public override void OnInspectorGUI()
    {
        var chapter = (ChapterData)target;

        serializedObject.Update();
        var prop = serializedObject.GetIterator();
        prop.NextVisible(true);
        while (prop.NextVisible(false))
        {
            if (prop.name == "allowedMonsters") continue;
            EditorGUILayout.PropertyField(prop, true);
        }
        serializedObject.ApplyModifiedProperties();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("스폰 몬스터 체크리스트", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("체크한 몬스터만 이 챕터에서 스폰됩니다. 하나도 체크하지 않으면 전체 몬스터로 대체됩니다.", MessageType.Info);

        foreach (var rank in new[] { MonsterRank.Normal, MonsterRank.Elite, MonsterRank.Boss })
        {
            var inRank = allMonsters.Where(m => m.myRank == rank).ToArray();
            if (inRank.Length == 0) continue;

            EditorGUILayout.LabelField(rank.ToString(), EditorStyles.miniBoldLabel);
            EditorGUI.indentLevel++;
            foreach (var m in inRank)
            {
                bool wasChecked = chapter.allowedMonsters.Contains(m);
                bool isChecked = EditorGUILayout.ToggleLeft($"{m.enemyID}  {m.enemyName}", wasChecked);
                if (isChecked != wasChecked)
                {
                    Undo.RecordObject(chapter, "Toggle Chapter Monster");
                    if (isChecked) chapter.allowedMonsters.Add(m);
                    else chapter.allowedMonsters.Remove(m);
                    EditorUtility.SetDirty(chapter);
                }
            }
            EditorGUI.indentLevel--;
        }
    }
}
