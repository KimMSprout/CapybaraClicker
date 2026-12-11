using System;
using System.Collections.Generic;
using System.Text;

// CSV 텍스트를 행마다 칸 배열로 나눈다. 따옴표로 감싼 칸(쉼표, 줄바꿈, "" 포함), 맨 앞 BOM, 빈 줄을 처리한다.
public static class CsvHelper
{
    private const char Separator = ',';
    private const char Quote = '"';
    private const char ByteOrderMark = '\uFEFF';

    // 텍스트를 행 목록으로 바꾼다. 따옴표로 감싸지 않은 칸은 앞뒤 공백을 지우고, 빈 줄은 건너뛴다.
    public static List<string[]> Parse(string text)
    {
        List<string[]> rows = new List<string[]>();

        // 빈 텍스트는 행이 없다
        if (string.IsNullOrEmpty(text))
        {
            return rows;
        }

        List<string> fields = new List<string>();
        StringBuilder field = new StringBuilder();
        bool inQuotes = false;
        bool wasQuoted = false;

        // 맨 앞 BOM은 내용이 아니므로 건너뛴다
        int start = text[0] == ByteOrderMark ? 1 : 0;

        for (int i = start; i < text.Length; i++)
        {
            char c = text[i];

            // 따옴표 안에서는 ""를 따옴표 하나로 읽고, 짝 없는 따옴표가 나오면 칸을 닫는다
            if (inQuotes)
            {
                if (c != Quote)
                {
                    field.Append(c);
                }
                else if (i + 1 < text.Length && text[i + 1] == Quote)
                {
                    field.Append(Quote);
                    i++;
                }
                else
                {
                    inQuotes = false;
                }

                continue;
            }

            // 칸 앞에 공백만 있었다면 따옴표 칸을 시작한다
            if (c == Quote && !wasQuoted && string.IsNullOrWhiteSpace(field.ToString()))
            {
                field.Clear();
                inQuotes = true;
                wasQuoted = true;
                continue;
            }

            // 쉼표면 칸을 끝낸다
            if (c == Separator)
            {
                CompleteField(fields, field, wasQuoted);
                wasQuoted = false;
                continue;
            }

            // 줄바꿈(\r\n, \n, \r)이면 칸과 행을 끝낸다
            if (c == '\r' || c == '\n')
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                {
                    i++;
                }

                CompleteField(fields, field, wasQuoted);
                CompleteRow(rows, fields, wasQuoted);
                wasQuoted = false;
                continue;
            }

            // 닫힌 따옴표 칸 뒤의 공백은 버리고, 나머지 글자는 칸에 붙인다
            if (wasQuoted && char.IsWhiteSpace(c))
            {
                continue;
            }

            field.Append(c);
        }

        // 따옴표가 닫히지 않은 채 끝났으면 잘못된 CSV다
        if (inQuotes)
        {
            throw new FormatException("CSV의 따옴표가 닫히지 않았습니다.");
        }

        // 마지막 줄이 줄바꿈 없이 끝났으면 그 행도 넣는다
        if (field.Length > 0 || fields.Count > 0 || wasQuoted)
        {
            CompleteField(fields, field, wasQuoted);
            CompleteRow(rows, fields, wasQuoted);
        }

        return rows;
    }

    // 모은 글자를 칸 하나로 넣는다. 따옴표로 감싼 칸은 공백을 그대로 둔다.
    private static void CompleteField(List<string> fields, StringBuilder field, bool wasQuoted)
    {
        string value = field.ToString();
        fields.Add(wasQuoted ? value : value.Trim());
        field.Clear();
    }

    // 모은 칸을 행 하나로 넣는다. 칸 하나가 비어 있는 줄은 빈 줄로 보고 버린다.
    private static void CompleteRow(List<string[]> rows, List<string> fields, bool lastFieldWasQuoted)
    {
        bool isBlankLine = fields.Count == 1 && fields[0].Length == 0 && !lastFieldWasQuoted;
        if (!isBlankLine)
        {
            rows.Add(fields.ToArray());
        }

        fields.Clear();
    }
}
