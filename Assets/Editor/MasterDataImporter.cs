using UnityEngine;
using UnityEditor;
using UnityEngine.Networking;
using System.Collections.Generic;

public partial class MasterDataImporter : EditorWindow
{
    
    

    [MenuItem("영지관리/모든 데이터 최신화")]
    public static void ImportAllData()
    {
        ImportExpGem();
        ImportDropItem();
        ImportMonsters();

        ImportMonsterBehaviors();
        ImportProjectiles();
        ImportBossPatterns();

        ImportResource();
        ImportBuilding();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
      
    }

    // 에디터에서 비동기 작업을 처리하기 위한 동기식 모사 함수
    static void FetchAndImport(string url, string folderName, System.Action<string[], string> parseAction)
    {
        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            var operation = www.SendWebRequest();

            // 에디터가 다운로드를 마칠 때까지 대기
            while (!operation.isDone) { }

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[임포트 실패] {folderName}: {www.error}");
                return;
            }

            string csvData = www.downloadHandler.text;
            string[] lines = csvData.Split('\n');

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                // 구글 시트 CSV의 쉼표 분리 (데이터 내 쉼표가 있을 경우를 대비해 Trim 추가)
                string[] values = lines[i].Split(',');
                parseAction(values, folderName);
            }
        }
    }
    // SO를 찾거나 새로 만드는 헬퍼 함수
    static T GetOrCreateSO<T>(string id, string folder) where T : ScriptableObject
    {
        string path = $"Assets/Resources/Data/{folder}/{id}.asset";
        T data = AssetDatabase.LoadAssetAtPath<T>(path);
        if (data == null)
        {
            data = CreateInstance<T>();
            AssetDatabase.CreateAsset(data, path);
        }
        return data;
    }

    // Rank;Rank 와 Chance;Chance 파싱 로직
    static List<DropRate> ParseDropRates(string ranksStr, string chancesStr)
    {
        List<DropRate> list = new List<DropRate>();
        string[] r = ranksStr.Split(';');
        string[] c = chancesStr.Split(';');
        for (int i = 0; i < r.Length; i++)
        {
            if (string.IsNullOrEmpty(r[i])) continue;
            System.Enum.TryParse(r[i].Trim(), out MonsterRank rank);
            float.TryParse(c[i], out float chance);
            list.Add(new DropRate { rank = rank, chance = chance });
        }
        return list;
    }
}