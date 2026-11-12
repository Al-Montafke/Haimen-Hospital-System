namespace Haimen_Hospital_System
{
    /// <summary>
    /// A top-to-bottom FlowLayoutPanel does not stretch its children (anchoring left and right collapses them to
    /// zero width). FlowFit.Apply makes every child as wide as the panel, including children added later.
    /// Call it in a view's constructor, after InitializeComponent().
    /// </summary>
    public static class FlowFit
    {
        public static void Apply(FlowLayoutPanel flow)
        {
            void Fit()
            {
                int width = flow.ClientSize.Width;
                foreach (Control c in flow.Controls)
                {
                    int w = Math.Max(0, width - c.Margin.Horizontal);
                    if (c.Width != w) c.Width = w;
                }
            }
            flow.SizeChanged += (_, _) => Fit();
            flow.ControlAdded += (_, _) => Fit();
            flow.Layout += (_, _) => Fit();
            Fit();
        }
    }
}
