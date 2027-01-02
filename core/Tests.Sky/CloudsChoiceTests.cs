using NUnit.Framework;

// Which clouds a machine draws when nobody says, and what overrules it (#1647): the names are the cards' own, as their drivers give them to Unity.
public class CloudsChoiceTests
{
    [TestCase("Apple", "Apple M2 Pro", 10922)]
    [TestCase("Apple", "Apple M4 Max", 49152)]
    [TestCase("Intel", "Intel(R) UHD Graphics 620", 8102)]
    [TestCase("Intel", "Intel(R) Iris(R) Xe Graphics", 16181)]
    [TestCase("Intel", "Intel(R) Arc(TM) Graphics", 18341)]
    [TestCase("Intel", "Intel(R) Arc(TM) 140V GPU (16GB)", 16384)]
    [TestCase("ATI", "AMD Radeon(TM) Graphics", 8115)]
    [TestCase("ATI", "AMD Radeon(TM) RX Vega 10 Graphics", 9994)]
    [TestCase("ATI", "AMD Radeon 780M Graphics", 12256)]
    [TestCase("AMD", "AMD Custom GPU 0405", 10240)]
    [TestCase("NVIDIA", "NVIDIA GeForce MX450", 1963)]
    [TestCase("NVIDIA", "NVIDIA GeForce RTX 3050 Laptop GPU", 3962)]
    [TestCase("ATI", "Radeon RX 570 Series", 4058)]
    [TestCase("Qualcomm", "Qualcomm(R) Adreno(TM) X1-85 GPU", 16384)]
    [TestCase("Microsoft", "Microsoft Basic Render Driver", 8000)]
    [TestCase("", "", 0)]
    public void AMacALaptopsSharedCardAndASmallOneDrawTheLightClouds(string vendor, string card, int megabytes) => Assert.That(CloudsChoice.LightOn(vendor, card, megabytes), Is.True);

    [TestCase("NVIDIA", "NVIDIA GeForce GTX 1060 6GB", 6052)]
    [TestCase("NVIDIA", "NVIDIA GeForce RTX 2060", 5980)]
    [TestCase("NVIDIA", "NVIDIA GeForce RTX 4070 Laptop GPU", 7948)]
    [TestCase("NVIDIA", "NVIDIA RTX A2000 12GB", 12045)]
    [TestCase("ATI", "Radeon (TM) RX 480 Graphics", 8148)]
    [TestCase("ATI", "AMD Radeon RX 6600M", 8176)]
    [TestCase("ATI", "AMD Radeon RX 9070 XT", 16304)]
    [TestCase("ATI", "Radeon RX Vega", 8176)]
    [TestCase("Intel", "Intel(R) Arc(TM) A770 Graphics", 16256)]
    [TestCase("Intel", "Intel(R) Arc(TM) B580 Graphics", 12216)]
    public void ACardWithSixGigabytesOfItsOwnDrawsTheFullOnes(string vendor, string card, int megabytes) => Assert.That(CloudsChoice.LightOn(vendor, card, megabytes), Is.False);

    [TestCase("NVIDIA", "NVIDIA GeForce RTX 4080 SUPER", 16048, true)]
    [TestCase("ATI", "AMD Radeon RX 6800 XT", 16338, true)]
    [TestCase("NVIDIA", "NVIDIA GeForce RTX 2060", 5954, false)]
    [TestCase("NVIDIA", "NVIDIA GeForce RTX 3070", 8018, false)]
    [TestCase("Apple", "Apple M2 Max", 65536, false)]
    [TestCase("Intel", "Intel(R) UHD Graphics 770", 16384, false)]
    public void OnlyAStrongCardBeginsWithTheWholePicture(string vendor, string card, int megabytes, bool whole) => Assert.That(CloudsChoice.BeginsWhole(vendor, card, megabytes), Is.EqualTo(whole));
}
