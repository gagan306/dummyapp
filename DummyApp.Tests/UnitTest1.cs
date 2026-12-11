using Xunit;

public class MathHelperTests
{
    [Fact]
    public void Add_ReturnsSum() => Assert.Equal(5, MathHelper.Add(2, 3));
}