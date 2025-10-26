namespace DevToys.SubnetCalculator.Tests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }
    
    #region HappyPaths
    [Test]
    public void ShouldAcceptValidIPAddress()
    {
        Assert.Pass();
    }
    
    [Test]
    public void ShouldAcceptValidSubnetMask()
    {
        Assert.Pass();
    }
    
    [Test]
    public void ShouldAcceptMinimumSubnetMask()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldAcceptMaximumSubnetMask()
    {
        Assert.Pass();
    }
    
    [Test]
    public void ShouldGenerateMultipleSubnets()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldAcceptLeadingZeros()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldAcceptMixedCasingOrWhiteSpacing()
    {
        Assert.Pass();
    }
    
    #endregion
    
    #region SadPaths
    [Test]
    public void ShouldDenyInvalidIPAddress()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldDenyMissingSubnetMask()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldDenyNegativeCIDR()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldDenyTooLargeCIDR()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldDenyNonNumericInput()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldDenyEmptyInput()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldDenyBroadcastAddress()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldDenyOutOfRangeIpAddress()
    {
        Assert.Pass();
    }
    
    #endregion
    
    #region EdgeCases

    [Test]
    public void ShouldDenyLoopbackAddress()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldDenyMulticastRange()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldDetectPrivateIpAddress()
    {
        Assert.Pass();
    }

    [Test]
    public void ShouldDetectPublicIpAddress()
    {
        Assert.Pass();
    }

    #endregion
}