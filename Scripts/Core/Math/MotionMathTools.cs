using Godot;
using System;

/// <summary>
/// 数学工具库 — Autoload 单例
/// 提供矩阵运算、向量运算、四元数转换、插值等工具方法
/// </summary>
public partial class MotionMathTools : Node
{
    public static MotionMathTools Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    #region 矩阵运算

    public float[,] Transpose(float[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        float[,] result = new float[cols, rows];

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                result[j, i] = matrix[i, j];

        return result;
    }

    public float[,] Multiply(float[,] a, float[,] b)
    {
        int aRows = a.GetLength(0);
        int aCols = a.GetLength(1);
        int bCols = b.GetLength(1);

        if (aCols != b.GetLength(0))
            throw new ArgumentException("矩阵维度不匹配");

        float[,] result = new float[aRows, bCols];

        for (int i = 0; i < aRows; i++)
            for (int j = 0; j < bCols; j++)
            {
                float sum = 0;
                for (int k = 0; k < aCols; k++)
                    sum += a[i, k] * b[k, j];
                result[i, j] = sum;
            }

        return result;
    }

    public float[,] Inverse2x2(float[,] m)
    {
        float a = m[0, 0], b = m[0, 1];
        float c = m[1, 0], d = m[1, 1];
        float det = a * d - b * c;

        if (Mathf.Abs(det) < 1e-10f)
            return new float[,] { { 1, 0 }, { 0, 1 } };

        return new float[,]
        {
            { d / det, -b / det },
            { -c / det, a / det }
        };
    }

    public float[,] Inverse3x3(float[,] m)
    {
        float a = m[0, 0], b = m[0, 1], c = m[0, 2];
        float d = m[1, 0], e = m[1, 1], f = m[1, 2];
        float g = m[2, 0], h = m[2, 1], i = m[2, 2];

        float det = a * (e * i - f * h) - b * (d * i - f * g) + c * (d * h - e * g);

        if (Mathf.Abs(det) < 1e-10f)
            return new float[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };

        float invDet = 1f / det;
        return new float[,]
        {
            { (e * i - f * h) * invDet, (c * h - b * i) * invDet, (b * f - c * e) * invDet },
            { (f * g - d * i) * invDet, (a * i - c * g) * invDet, (c * d - a * f) * invDet },
            { (d * h - e * g) * invDet, (b * g - a * h) * invDet, (a * e - b * d) * invDet }
        };
    }

    #endregion

    #region 向量运算

    public static float Dot(Vector3 a, Vector3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

    public static Vector3 Cross(Vector3 a, Vector3 b) => new(
        a.Y * b.Z - a.Z * b.Y,
        a.Z * b.X - a.X * b.Z,
        a.X * b.Y - a.Y * b.X
    );

    public static Vector3 Normalize(Vector3 v)
    {
        float len = v.Length();
        return len < 1e-10f ? Vector3.Zero : v / len;
    }

    #endregion

    #region 四元数与旋转

    public float[,] QuaternionToMatrix(Quaternion q)
    {
        float xx = q.X * q.X, xy = q.X * q.Y, xz = q.X * q.Z, xw = q.X * q.W;
        float yy = q.Y * q.Y, yz = q.Y * q.Z, yw = q.Y * q.W;
        float zz = q.Z * q.Z, zw = q.Z * q.W;

        return new float[,]
        {
            { 1 - 2 * (yy + zz), 2 * (xy - zw),     2 * (xz + yw) },
            { 2 * (xy + zw),     1 - 2 * (xx + zz), 2 * (yz - xw) },
            { 2 * (xz - yw),     2 * (yz + xw),     1 - 2 * (xx + yy) }
        };
    }

    #endregion

    #region 插值

    public static float Lerp(float a, float b, float t) => a + (b - a) * Mathf.Clamp(t, 0f, 1f);

    public Quaternion Slerp(Quaternion a, Quaternion b, float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);

        float dot = a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
        if (dot < 0)
        {
            b = new Quaternion(-b.X, -b.Y, -b.Z, -b.W);
            dot = -dot;
        }

        const float threshold = 0.9995f;
        if (dot > threshold)
        {
            return new Quaternion(
                Lerp(a.X, b.X, t), Lerp(a.Y, b.Y, t),
                Lerp(a.Z, b.Z, t), Lerp(a.W, b.W, t)
            ).Normalized();
        }

        float theta0 = Mathf.Acos(dot);
        float theta = theta0 * t;
        float sinTheta = Mathf.Sin(theta);
        float sinTheta0 = Mathf.Sin(theta0);

        float s0 = Mathf.Cos(theta) - dot * sinTheta / sinTheta0;
        float s1 = sinTheta / sinTheta0;

        return new Quaternion(
            s0 * a.X + s1 * b.X, s0 * a.Y + s1 * b.Y,
            s0 * a.Z + s1 * b.Z, s0 * a.W + s1 * b.W
        ).Normalized();
    }

    #endregion
}
