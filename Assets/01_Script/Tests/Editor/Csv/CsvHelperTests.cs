using System;
using System.Collections.Generic;
using NUnit.Framework;

// CsvHelper가 쉼표, 줄바꿈, 따옴표 칸, BOM, 빈 줄을 바르게 나누는지 확인한다.
public class CsvHelperTests
{
    [Test]
    public void 빈_텍스트면_행이_없다()
    {
        // 실행
        List<string[]> rows = CsvHelper.Parse(string.Empty);

        // 확인: 행이 없다
        Assert.That(rows, Is.Empty);
    }

    [Test]
    public void 쉼표와_줄바꿈으로_칸과_행을_나눈다()
    {
        // 실행
        List<string[]> rows = CsvHelper.Parse("a,b,c\n1,2,3");

        // 확인: 2행 3칸으로 나뉜다
        Assert.That(rows.Count, Is.EqualTo(2));
        Assert.That(rows[0], Is.EqualTo(new[] { "a", "b", "c" }));
        Assert.That(rows[1], Is.EqualTo(new[] { "1", "2", "3" }));
    }

    [Test]
    public void CRLF와_CR_줄바꿈도_행을_나눈다()
    {
        // 실행
        List<string[]> rows = CsvHelper.Parse("a\r\nb\rc");

        // 확인: 3행이다
        Assert.That(rows.Count, Is.EqualTo(3));
        Assert.That(rows[2], Is.EqualTo(new[] { "c" }));
    }

    [Test]
    public void 맨_앞_BOM과_빈_줄과_마지막_줄바꿈은_무시한다()
    {
        // 실행
        List<string[]> rows = CsvHelper.Parse("\uFEFFa,b\n\n   \n1,2\n");

        // 확인: BOM 없는 헤더와 데이터 한 줄만 남는다
        Assert.That(rows.Count, Is.EqualTo(2));
        Assert.That(rows[0], Is.EqualTo(new[] { "a", "b" }));
        Assert.That(rows[1], Is.EqualTo(new[] { "1", "2" }));
    }

    [Test]
    public void 따옴표_없는_칸은_앞뒤_공백을_지운다()
    {
        // 실행
        List<string[]> rows = CsvHelper.Parse(" a , b ");

        // 확인: 공백이 지워진다
        Assert.That(rows[0], Is.EqualTo(new[] { "a", "b" }));
    }

    [Test]
    public void 따옴표_칸은_쉼표와_줄바꿈과_공백을_그대로_둔다()
    {
        // 실행
        List<string[]> rows = CsvHelper.Parse("\" a,b \",\"x\ny\"");

        // 확인: 한 행 두 칸이고 안의 글자가 그대로다
        Assert.That(rows.Count, Is.EqualTo(1));
        Assert.That(rows[0], Is.EqualTo(new[] { " a,b ", "x\ny" }));
    }

    [Test]
    public void 따옴표_칸의_두_따옴표는_따옴표_하나로_읽는다()
    {
        // 실행
        List<string[]> rows = CsvHelper.Parse("\"say \"\"hi\"\"\"");

        // 확인
        Assert.That(rows[0], Is.EqualTo(new[] { "say \"hi\"" }));
    }

    [Test]
    public void 빈_칸도_칸으로_센다()
    {
        // 실행
        List<string[]> rows = CsvHelper.Parse("a,,c,");

        // 확인: 4칸이고 비어 있는 칸이 있다
        Assert.That(rows[0], Is.EqualTo(new[] { "a", "", "c", "" }));
    }

    [Test]
    public void 따옴표가_닫히지_않으면_FormatException을_던진다()
    {
        // 실행과 확인
        Assert.Throws<FormatException>(() => CsvHelper.Parse("a,\"b"));
    }
}
