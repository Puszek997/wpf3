namespace wpf3;

public class Rozkminka
{
}

// public class MyVisualHost : FrameworkElement
// {
//     private readonly VisualCollection _children;
//
//     public MyVisualHost()
//     {
//         _children = new VisualCollection(this)
//         {
//             CreateRectangle(),
//             CreateCircle()
//         };
//
//         MouseLeftButtonUp += OnMouseClick;
//     }
//
//     private DrawingVisual CreateRectangle()
//     {
//         DrawingVisual visual = new();
//
//         using var dc = visual.RenderOpen();
//         dc.DrawRectangle(
//             Brushes.LightBlue,
//             new Pen(Brushes.Black, 2),
//             new Rect(50, 50, 200, 100)
//         );
//
//         return visual;
//     }
//
//     private DrawingVisual CreateCircle()
//     {
//         DrawingVisual visual = new();
//
//         using var dc = visual.RenderOpen();
//         dc.DrawEllipse(
//             Brushes.Red,
//             new Pen(Brushes.Black, 2),
//             new Point(350, 100),
//             50,
//             50
//         );
//
//         return visual;
//     }
//
//     protected override int VisualChildrenCount
//         => _children.Count;
//
//     protected override Visual GetVisualChild(int index)
//     {
//         return _children[index];
//     }
//
//     private void OnMouseClick(object sender, MouseButtonEventArgs e)
//     {
//         var pt = e.GetPosition(this);
//
//         VisualTreeHelper.HitTest(
//             this,
//             null,
//             HitTestCallback,
//             new PointHitTestParameters(pt)
//         );
//     }
//
//     private HitTestResultBehavior HitTestCallback(HitTestResult result)
//     {
//         if (result.VisualHit is DrawingVisual dv)
//             dv.Opacity = Math.Abs(dv.Opacity - 1.0) < 0.001 ? 0.4 : 1.0;
//
//         return HitTestResultBehavior.Stop;
//     }
// }