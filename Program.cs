namespace DesignSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var baseTextStyle = new Style("Inter", 14, "#000000");
            var accentTextStyle = new Style("Montserrat", 16, "#ff0000");

            var baseEffects = new List<Effect>
            {
                new Effect("shadow", 0.4f),
                new Effect("blur", 0.1f)
            };

            var baseInteractions = new List<Interaction>
            {
                new Interaction("hover", "underline"),
                new Interaction("click", "open")
            };

            var titleLayer = new Layer(
                "title",
                baseTextStyle,
                baseEffects,
                baseInteractions
            );

            var contentLayer = new Layer(
                "content",
                baseTextStyle,
                baseEffects,
                new List<Interaction>()
            );

            var basePage = new DesignObject(
                "page-template",
                new List<Layer> { titleLayer, contentLayer }
            );

            var storage = new PrototypeStorage();
            storage.Register("article-page", basePage);

            var articlePage1 = storage.Create("article-page");
            var articlePage2 = storage.Create("article-page");

            var modifiedLayers = new List<Layer>();
            foreach (var layer in articlePage2.Layers)
            {
                if (layer.Name == "title")
                {
                    modifiedLayers.Add(
                        new Layer(
                            layer.Name,
                            accentTextStyle,
                            layer.Effects,
                            layer.Interactions
                        )
                    );
                }
                else
                {
                    modifiedLayers.Add(layer);
                }
            }

            articlePage2 = new DesignObject(articlePage2.Id, modifiedLayers);

            Console.WriteLine("base template layers:");
            foreach (var layer in basePage.Layers)
            {
                Console.WriteLine(layer.Name + " " + layer.Style.Color);
            }

            Console.WriteLine("first page layers:");
            foreach (var layer in articlePage1.Layers)
            {
                Console.WriteLine(layer.Name + " " + layer.Style.Color);
            }

            Console.WriteLine("second page layers:");
            foreach (var layer in articlePage2.Layers)
            {
                Console.WriteLine(layer.Name + " " + layer.Style.Color);
            }
        }
    }
}