using UnityEngine;

/// A Bézier curve. Its control points are the child objects of this GameObject
/// (in Hierarchy order). 4 children = a cubic Bézier curve.
/// Points on the curve are computed with the De Casteljau algorithm:
/// we repeatedly interpolate (Lerp) between neighbouring points until one point is left.
public class BezierCurve : MonoBehaviour
{
    [SerializeField] private int gizmoSegments = 40;   // how smooth the yellow preview line is

    public int ControlPointCount => transform.childCount;

    /// Returns the point on the curve at parameter t (0 = start, 1 = end).
    public Vector3 GetPoint(float t)
    {
        int n = transform.childCount;
        if (n == 0) return transform.position;

        // 1. Copy the world positions of the control points
        Vector3[] points = new Vector3[n];
        for (int i = 0; i < n; i++)
            points[i] = transform.GetChild(i).position;

        // 2. De Casteljau: each pass replaces the points with the Lerp between neighbours.
        //    4 points -> 3 -> 2 -> 1. The last remaining point lies on the curve.
        for (int level = n - 1; level > 0; level--)
        {
            for (int i = 0; i < level; i++)
                points[i] = Vector3.Lerp(points[i], points[i + 1], t);
        }
        return points[0];
    }

    /// Draws the curve (yellow) and the control polygon (grey) in the Scene view.
    private void OnDrawGizmos()
    {
        if (transform.childCount < 2) return;

        Gizmos.color = Color.gray;
        for (int i = 0; i < transform.childCount - 1; i++)
            Gizmos.DrawLine(transform.GetChild(i).position, transform.GetChild(i + 1).position);

        Gizmos.color = Color.yellow;
        Vector3 previous = GetPoint(0f);
        for (int s = 1; s <= gizmoSegments; s++)
        {
            Vector3 next = GetPoint(s / (float)gizmoSegments);
            Gizmos.DrawLine(previous, next);
            previous = next;
        }
    }
}
