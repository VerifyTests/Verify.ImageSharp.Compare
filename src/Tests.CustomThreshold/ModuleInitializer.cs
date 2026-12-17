static class ModuleInitializer
{
    [ModuleInitializer]
    public static void Init()
    {
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        VerifyImageSharpCompare.RegisterComparers(threshold: 10);
        VerifierSettings.InitializePlugins();
    }
}
