using System;
using System.Collections.Generic;
using NUnit.Framework;

// 서버 출석 보상 JSON을 DTO로 읽어 1~7일차 보상 목록으로 바꾸고, 형식이 틀리면 막는지 확인한다.
public class AttendanceRewardJsonParserTests
{
    // 서버가 주는 형식 그대로의 보상표. {0}에 1일차 칸을 넣는다
    private const string TemplateJson =
        "{{\"rewards\":[{0}," +
        "{{\"day\":2,\"type\":\"Gold\",\"amount\":200}}," +
        "{{\"day\":3,\"type\":\"Gem\",\"amount\":5}}," +
        "{{\"day\":4,\"type\":\"Gold\",\"amount\":400}}," +
        "{{\"day\":5,\"type\":\"Gold\",\"amount\":500}}," +
        "{{\"day\":6,\"type\":\"Gold\",\"amount\":600}}," +
        "{{\"day\":7,\"type\":\"Gem\",\"amount\":30}}]}}";

    private const string ValidFirstDay = "{\"day\":1,\"type\":\"Gold\",\"amount\":100}";

    [Test]
    public void 올바른_JSON이면_DaysPerCycle칸의_보상을_돌려준다()
    {
        // 실행
        IReadOnlyList<AttendanceReward> rewards = AttendanceRewardJsonParser.Parse(string.Format(TemplateJson, ValidFirstDay));

        // 확인: 칸 수가 DaysPerCycle과 같고 1일차와 3일차 값이 맞다
        Assert.That(rewards.Count, Is.EqualTo(Attendance.DaysPerCycle));
        Assert.That(rewards[0].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(rewards[2].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }

    [Test]
    public void 일차_순서가_섞여_있어도_일차_칸에_넣는다()
    {
        // 준비: 7일차부터 거꾸로 적은 JSON
        string json = "{\"rewards\":[" +
                      "{\"day\":7,\"type\":\"Gem\",\"amount\":30},{\"day\":6,\"type\":\"Gold\",\"amount\":60}," +
                      "{\"day\":5,\"type\":\"Gold\",\"amount\":50},{\"day\":4,\"type\":\"Gold\",\"amount\":40}," +
                      "{\"day\":3,\"type\":\"Gold\",\"amount\":30},{\"day\":2,\"type\":\"Gold\",\"amount\":20}," +
                      "{\"day\":1,\"type\":\"Gold\",\"amount\":10}]}";

        // 실행
        IReadOnlyList<AttendanceReward> rewards = AttendanceRewardJsonParser.Parse(json);

        // 확인: 0번 칸이 1일차, 6번 칸이 7일차다
        Assert.That(rewards[0].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 10)));
        Assert.That(rewards[6].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 30)));
    }

    [Test]
    public void 재화_이름의_대소문자가_달라도_읽는다()
    {
        // 준비: 소문자 재화 이름과 소수 금액
        string json = string.Format(TemplateJson, "{\"day\":1,\"type\":\"gold\",\"amount\":1.5}");

        // 실행
        IReadOnlyList<AttendanceReward> rewards = AttendanceRewardJsonParser.Parse(json);

        // 확인
        Assert.That(rewards[0].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 1.5)));
    }

    [Test]
    public void null이면_ArgumentNullException을_던진다()
    {
        // 실행과 확인
        Assert.Throws<ArgumentNullException>(() => AttendanceRewardJsonParser.Parse(null));
    }

    [TestCase("")]
    [TestCase("{}")]
    [TestCase("not json")]
    [TestCase("day,type,amount\n1,Gold,100")]
    public void JSON이_아니거나_rewards가_없으면_FormatException을_던진다(string json)
    {
        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardJsonParser.Parse(json));
    }

    [Test]
    public void 일차가_빠지면_FormatException을_던진다()
    {
        // 준비: 1일차만 있고 2~7일차가 빠진 JSON
        string json = "{\"rewards\":[{\"day\":1,\"type\":\"Gold\",\"amount\":100}]}";

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardJsonParser.Parse(json));
    }

    [Test]
    public void 같은_일차가_두_번_있으면_FormatException을_던진다()
    {
        // 준비: 1일차 자리에 2일차를 한 번 더 넣은 JSON
        string json = string.Format(TemplateJson, "{\"day\":2,\"type\":\"Gold\",\"amount\":999}");

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardJsonParser.Parse(json));
    }

    [TestCase(0)]
    [TestCase(8)]
    [TestCase(-1)]
    public void 일차가_1부터_7이_아니면_FormatException을_던진다(int day)
    {
        // 준비: 1일차 칸의 일차를 바꾼 JSON
        string json = string.Format(TemplateJson, $"{{\"day\":{day},\"type\":\"Gold\",\"amount\":100}}");

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardJsonParser.Parse(json));
    }

    [TestCase("Diamond")]
    [TestCase("Count")]
    [TestCase("0")]
    [TestCase("")]
    public void 모르는_재화_종류면_FormatException을_던진다(string currencyType)
    {
        // 준비: 1일차의 재화 종류를 바꾼 JSON
        string json = string.Format(TemplateJson, $"{{\"day\":1,\"type\":\"{currencyType}\",\"amount\":100}}");

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardJsonParser.Parse(json));
    }

    [Test]
    public void 재화_종류가_없으면_FormatException을_던진다()
    {
        // 준비: 1일차 칸에서 type을 뺀 JSON
        string json = string.Format(TemplateJson, "{\"day\":1,\"amount\":100}");

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardJsonParser.Parse(json));
    }

    [TestCase("0")]
    [TestCase("-5")]
    public void 금액이_0보다_크지_않으면_FormatException을_던진다(string amount)
    {
        // 준비: 1일차의 금액을 바꾼 JSON
        string json = string.Format(TemplateJson, $"{{\"day\":1,\"type\":\"Gold\",\"amount\":{amount}}}");

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardJsonParser.Parse(json));
    }
}
