using NUnit.Framework;

// EmailSpecification이 「이름@도메인.끝」 꼴만 통과시키는지 경계값으로 확인한다.
public class EmailSpecificationTests
{
    private EmailSpecification _spec;

    [SetUp]
    public void SetUp()
    {
        // 테스트마다 새 명세를 만든다
        _spec = new EmailSpecification();
    }

    [Test]
    public void 이름_골뱅이_도메인_점_끝_꼴이면_통과한다()
    {
        // 가장 기본적인 맞는 꼴
        string email = "user@example.com";

        Assert.That(_spec.IsSatisfiedBy(email), Is.True);
    }

    [Test]
    public void 앞뒤_공백과_대문자가_섞여_있어도_통과한다()
    {
        // 앞뒤 공백은 빼고 보고, 대문자도 꼴에는 상관없다
        string email = "  User@Example.COM  ";

        Assert.That(_spec.IsSatisfiedBy(email), Is.True);
    }

    [Test]
    public void 골뱅이가_없으면_통과하지_못한다()
    {
        // 이름과 도메인을 나누는 @가 없다
        string email = "userexample.com";

        Assert.That(_spec.IsSatisfiedBy(email), Is.False);
    }

    [Test]
    public void 도메인에_점이_없으면_통과하지_못한다()
    {
        // @ 뒤에 「.끝」이 없다
        string email = "user@example";

        Assert.That(_spec.IsSatisfiedBy(email), Is.False);
    }

    [Test]
    public void 가운데에_공백이_있으면_통과하지_못한다()
    {
        // 앞뒤가 아닌 이름 안에 공백이 있다
        string email = "us er@example.com";

        Assert.That(_spec.IsSatisfiedBy(email), Is.False);
    }

    [Test]
    public void null이면_통과하지_못한다()
    {
        // 이메일이 아예 없다
        Assert.That(_spec.IsSatisfiedBy(null), Is.False);
    }

    [Test]
    public void 빈_글자면_통과하지_못한다()
    {
        // 글자가 하나도 없다
        Assert.That(_spec.IsSatisfiedBy(string.Empty), Is.False);
    }
}
