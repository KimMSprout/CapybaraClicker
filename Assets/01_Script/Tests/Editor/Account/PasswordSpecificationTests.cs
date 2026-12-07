using NUnit.Framework;

// PasswordSpecification의 길이(8~30자)와 영문·숫자 조건 경계값을 확인한다.
public class PasswordSpecificationTests
{
    private PasswordSpecification _spec;

    [SetUp]
    public void SetUp()
    {
        // 테스트마다 새 명세를 만든다
        _spec = new PasswordSpecification();
    }

    [Test]
    public void 영문과_숫자가_섞인_7자면_통과하지_못한다()
    {
        // 영문 1자 + 숫자 6자 = 7자
        string password = "a" + new string('1', 6);

        Assert.That(_spec.IsSatisfiedBy(password), Is.False);
    }

    [Test]
    public void 영문과_숫자가_섞인_8자면_통과한다()
    {
        // 영문 1자 + 숫자 7자 = 8자
        string password = "a" + new string('1', 7);

        Assert.That(_spec.IsSatisfiedBy(password), Is.True);
    }

    [Test]
    public void 영문과_숫자가_섞인_30자면_통과한다()
    {
        // 영문 1자 + 숫자 29자 = 30자
        string password = "a" + new string('1', 29);

        Assert.That(_spec.IsSatisfiedBy(password), Is.True);
    }

    [Test]
    public void 영문과_숫자가_섞인_31자면_통과하지_못한다()
    {
        // 영문 1자 + 숫자 30자 = 31자
        string password = "a" + new string('1', 30);

        Assert.That(_spec.IsSatisfiedBy(password), Is.False);
    }

    [Test]
    public void 영문만_있으면_통과하지_못한다()
    {
        // 길이는 맞지만 숫자가 없다
        string password = "abcdefgh";

        Assert.That(_spec.IsSatisfiedBy(password), Is.False);
    }

    [Test]
    public void 숫자만_있으면_통과하지_못한다()
    {
        // 길이는 맞지만 영문이 없다
        string password = "12345678";

        Assert.That(_spec.IsSatisfiedBy(password), Is.False);
    }

    [Test]
    public void null이면_통과하지_못한다()
    {
        // 비밀번호가 아예 없다
        Assert.That(_spec.IsSatisfiedBy(null), Is.False);
    }

    [Test]
    public void 빈_글자면_통과하지_못한다()
    {
        // 글자가 하나도 없다
        Assert.That(_spec.IsSatisfiedBy(string.Empty), Is.False);
    }
}
