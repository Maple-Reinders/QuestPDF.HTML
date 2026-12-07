using HtmlAgilityPack;
using HTMLToQPDF.Components;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HTMLQuestPDF.Components.Tags
{
    internal class ImgComponent : BaseHTMLComponent
    {
        private readonly GetImgBySrc getImgBySrc;

        public ImgComponent(HtmlNode node, HTMLComponentsArgs args) : base(node, args)
        {
            this.getImgBySrc = args.GetImgBySrc;
        }

        protected override void ComposeSingle(IContainer container)
        {
            // Get image attributes
            string src = node.GetAttributeValue("src", "");
            int? height = int.TryParse(node.GetAttributeValue("height", ""), out int heightInt) ? heightInt : null;
            int? width = int.TryParse(node.GetAttributeValue("width", ""), out int widthInt) ? widthInt : null;

            byte[] img = getImgBySrc(src) ?? Placeholders.Image(width ?? 200, height ?? 100);

            // Add another container with specified dimensions, then add image to that
            // because Images do not have height/width settings
            var imgContainer = container
                .AlignCenter()
                .Container();

            // Apply dimensions to container, converting px to pt at 3/4
            // Use MaxWidth/Height - grows container to dimension specified or page width/height
            if (width.HasValue)
            {
                // Use fitwidth so that it doesn't try to fit height, which causes shrinking when
                // the image is placed near the bottom of the page
                imgContainer = imgContainer.MaxWidth(width.Value * 0.75f);
                imgContainer.Image(img).FitWidth();
            }
            // Only apply height if there is no width to avoid tiny sizing issues from aspect ratio calculations
            // Fit area so it doesn't overlfow horizontally
            else if (height.HasValue)
            {
                imgContainer = imgContainer.MaxHeight(height.Value * 0.75f);
                imgContainer.Image(img).FitArea();
            }
            // Defualt width
            else
            {
                imgContainer = imgContainer.MaxWidth(400);
                imgContainer.Image(img).FitWidth();
            }
        }
    }
}