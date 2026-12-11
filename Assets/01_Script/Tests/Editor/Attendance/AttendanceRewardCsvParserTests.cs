using System;
using System.Collections.Generic;
using NUnit.Framework;

// 서버 출석 보상 CSV를 1~7일차 보상 목록으로 바꾸고, 형식이 틀리면 막는지 확인한다.
public class AttendanceRewardCsvParserTests
{
    private const string ValidCsv =
        "day,type,amount\n" +
        "1,Gold,100\n" +
        "2,Gold,200\n" +
        "3,Gem,5\n" +
        "4,Gold,400\n" +
        "5,Gold,500\n" +
        "6,Ruby,1\n" +
        "7,Gem,30\n";

    [Test]
    public void 올바른_CSV면_DaysPerCycle칸의_보상을_돌려준다()
    {
        // 실행
        IReadOnlyList<AttendanceReward> rewards = AttendanceRewardCsvParser.Parse(ValidCsv);

        // 확인: 칸 수가 DaysPerCycle과 같고 1일차와 3일차 값이 맞다
        Assert.That(rewards.Count, Is.EqualTo(Attendance.DaysPerCycle));
        Assert.That(rewards[0].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(rewards[2].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }

    [Test]
    public void 일차_순서가_섞여_있어도_일차_칸에_넣는다()
    {
        // 준비: 7일차부터 거꾸로 적은 CSV
        string csv = "day,type,amount\n" +
                     "7,Gem,30\n6,Gold,60\n5,Gold,50\n4,Gold,40\n3,Gold,30\n2,Gold,20\n1,Gold,10";

        // 실행
        IReadOnlyList<AttendanceReward> rewards = AttendanceRewardCsvParser.Parse(csv);

        // 확인: 0번 칸이 1일차, 6번 칸이 7일차다
        Assert.That(rewards[0].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 10)));
        Assert.That(rewards[6].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 30)));
    }

    [Test]
    public void BOM과_CRLF와_대소문자가_달라도_읽는다()
    {
        // 준비: BOM, CRLF, 대문자 헤더, 소문자 재화 이름, 소수 금액
        string csv = "\uFEFFDAY,Type,Amount\r\n" +
                     "1,gold,1.5\r\n2,GEM,2\r\n3,Gold,3\r\n4,Gold,4\r\n5,Gold,5\r\n6,Gold,6\r\n7,Gold,7\r\n";

        // 실행
        IReadOnlyList<AttendanceReward> rewards = AttendanceRewardCsvParser.Parse(csv);

        // 확인
        Assert.That(rewards[0].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 1.5)));
        Assert.That(rewards[1].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 2)));
    }

    [Test]
    public void null이면_ArgumentNullException을_던진다()
    {
        // 실행과 확인
        Assert.Throws<ArgumentNullException>(() => AttendanceRewardCsvParser.Parse(null));
    }

    [TestCase("")]
    [TestCase("day,currencyType,amount\n1,Gold,100")]
    [TestCase("1,Gold,100\n2,Gold,200")]
    public void 헤더가_없거나_다르면_FormatException을_던진다(string csv)
    {
        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [Test]
    public void 일차가_빠지면_FormatException을_던진다()
    {
        // 준비: 7일차 줄을 뺀 CSV
        string csv = ValidCsv.Replace("7,Gem,30\n", string.Empty);

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [Test]
    public void 같은_일차가_두_번_있으면_FormatException을_던진다()
    {
        // 준비: 1일차를 한 번 더 넣은 CSV
        string csv = ValidCsv + "1,Gold,999\n";

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [TestCase("0,Gold,100")]
    [TestCase("8,Gold,100")]
    [TestCase("a,Gold,100")]
    [TestCase("1.5,Gold,100")]
    public void 일차가_1부터_7_정수가_아니면_FormatException을_던진다(string badRow)
    {
        // 준비: 잘못된 일차 줄을 맨 앞에 넣은 CSV
        string csv = ValidCsv.Replace("1,Gold,100\n", badRow + "\n");

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [TestCase("Diamond")]
    [TestCase("Count")]
    [TestCase("0")]
    [TestCase("")]
    public void 모르는_재화_종류면_FormatException을_던진다(string currencyType)
    {
        // 준비: 1일차의 재화 종류를 바꾼 CSV
        string csv = ValidCsv.Replace("1,Gold,100\n", $"1,{currencyType},100\n");

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [TestCase("0")]
    [TestCase("-5")]
    [TestCase("abc")]
    [TestCase("NaN")]
    [TestCase("")]
    public void 금액이_0보다_큰_숫자가_아니면_FormatException을_던진다(string amount)
    {
        // 준비: 1일차의 금액을 바꾼 CSV
        string csv = ValidCsv.Replace("1,Gold,100\n", $"1,Gold,{amount}\n");

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }

    [Test]
    public void 칸_수가_다르면_FormatException을_던진다()
    {
        // 준비: 1일차 줄에 칸을 하나 더 붙인 CSV
        string csv = ValidCsv.Replace("1,Gold,100\n", "1,Gold,100,extra\n");

        // 실행과 확인
        Assert.Throws<FormatException>(() => AttendanceRewardCsvParser.Parse(csv));
    }
}
