using System;
using System.Collections.Generic;
using UnityEngine;

// Data Dragon JSON의 "data": {"Aatrox": {...}, "Ahri": {...}}처럼 ID를 키로 한 객체를 Dictionary로 읽는다.
// JsonUtility는 Dictionary를 읽지 못하므로 data를 훑어 ID마다 값 객체를 잘라 내고, 그 한 칸씩을 JsonUtility로 읽는다.
// 목록(champion.json)과 상세(champion/{ID}.json)가 같은 모양이라 둘 다 이것으로 읽는다.
public static class LoLDataJsonParser
{
    // jsonText의 data 객체를 읽어 ID → T로 담아 돌려준다. data가 없거나 모양이 다르면 FormatException을 던진다
    public static Dictionary<string, T> ParseData<T>(string jsonText)
    {
        Dictionary<string, T> result = new Dictionary<string, T>();

        // 1. "data" 키 뒤의 여는 중괄호를 찾는다
        int dataKeyIndex = jsonText.IndexOf("\"data\"", StringComparison.Ordinal);
        if (dataKeyIndex < 0)
        {
            throw new FormatException("JSON에 data가 없습니다.");
        }

        int index = jsonText.IndexOf('{', dataKeyIndex) + 1;

        while (index < jsonText.Length)
        {
            // 2. 칸 사이의 공백과 쉼표를 건너뛰고, 닫는 중괄호면 data가 끝난 것이다
            char current = jsonText[index];
            if (char.IsWhiteSpace(current) || current == ',')
            {
                index++;
                continue;
            }

            if (current == '}')
            {
                break;
            }

            // 3. 따옴표 안의 키(ID)를 읽는다
            if (current != '"')
            {
                throw new FormatException($"JSON의 data {index}번째 글자에서 키를 찾지 못했습니다.");
            }

            int keyEnd = jsonText.IndexOf('"', index + 1);
            string id = jsonText.Substring(index + 1, keyEnd - index - 1);

            // 4. 값 객체의 여는 중괄호부터 짝이 맞는 닫는 중괄호까지 찾는다. 문자열 안의 중괄호와 따옴표는 세지 않는다
            int objectStart = jsonText.IndexOf('{', keyEnd);
            int depth = 0;
            bool isInString = false;
            int objectEnd = objectStart;
            for (; objectEnd < jsonText.Length; objectEnd++)
            {
                char c = jsonText[objectEnd];
                if (isInString)
                {
                    if (c == '\\')
                    {
                        objectEnd++;
                    }
                    else if (c == '"')
                    {
                        isInString = false;
                    }
                }
                else if (c == '"')
                {
                    isInString = true;
                }
                else if (c == '{')
                {
                    depth++;
                }
                else if (c == '}')
                {
                    depth--;
                    if (depth == 0)
                    {
                        break;
                    }
                }
            }

            // 5. 잘라 낸 한 칸을 JsonUtility로 읽어 ID로 담는다
            string valueJson = jsonText.Substring(objectStart, objectEnd - objectStart + 1);
            result[id] = JsonUtility.FromJson<T>(valueJson);

            index = objectEnd + 1;
        }

        return result;
    }
}
