namespace ProbablyHelpful
{
    public class Mod : ModBase<Mod>, IMod
    {
        public override string MOD_ID => "probably_helpful";
        public override string MOD_NAME => "Probably Helpful";

        public override void RegisterAll()
        {
            // RegisterItem<SomeItem>();
        }
    }
}