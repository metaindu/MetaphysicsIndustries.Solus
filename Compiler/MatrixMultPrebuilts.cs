using System;

namespace MetaphysicsIndustries.Solus.Compiler;

public static class MatrixMultPrebuilts
{
    // c = a * b
    // a is a MxN matrix, b is NxP, c is MxP

    public static float[,] MatrixMult111(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        return c;
    }

    public static float[,] MatrixMult112(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        return c;
    }

    public static float[,] MatrixMult113(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[0,2] = a[0, 0] * b[0, 2];
        return c;
    }

    public static float[,] MatrixMult114(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[0,2] = a[0, 0] * b[0, 2];
        c[0,3] = a[0, 0] * b[0, 3];
        return c;
    }

    public static float[,] MatrixMult121(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        return c;
    }

    public static float[,] MatrixMult122(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        return c;
    }

    public static float[,] MatrixMult123(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2];
        return c;
    }

    public static float[,] MatrixMult124(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3];
        return c;
    }

    public static float[,] MatrixMult131(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        return c;
    }

    public static float[,] MatrixMult132(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        return c;
    }

    public static float[,] MatrixMult133(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2];
        return c;
    }

    public static float[,] MatrixMult134(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3] + a[0, 2] * b[2, 3];
        return c;
    }

    public static float[,] MatrixMult141(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        return c;
    }

    public static float[,] MatrixMult142(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        return c;
    }

    public static float[,] MatrixMult143(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2] + a[0, 3] * b[3, 2];
        return c;
    }

    public static float[,] MatrixMult144(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2] + a[0, 3] * b[3, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3] + a[0, 2] * b[2, 3] + a[0, 3] * b[3, 3];
        return c;
    }

    public static float[,] MatrixMult211(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[1,0] = a[1, 0] * b[0, 0];
        return c;
    }

    public static float[,] MatrixMult212(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[1,0] = a[1, 0] * b[0, 0];
        c[1,1] = a[1, 0] * b[0, 1];
        return c;
    }

    public static float[,] MatrixMult213(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[0,2] = a[0, 0] * b[0, 2];
        c[1,0] = a[1, 0] * b[0, 0];
        c[1,1] = a[1, 0] * b[0, 1];
        c[1,2] = a[1, 0] * b[0, 2];
        return c;
    }

    public static float[,] MatrixMult214(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[0,2] = a[0, 0] * b[0, 2];
        c[0,3] = a[0, 0] * b[0, 3];
        c[1,0] = a[1, 0] * b[0, 0];
        c[1,1] = a[1, 0] * b[0, 1];
        c[1,2] = a[1, 0] * b[0, 2];
        c[1,3] = a[1, 0] * b[0, 3];
        return c;
    }

    public static float[,] MatrixMult221(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        return c;
    }

    public static float[,] MatrixMult222(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1];
        return c;
    }

    public static float[,] MatrixMult223(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2];
        return c;
    }

    public static float[,] MatrixMult224(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2];
        c[1,3] = a[1, 0] * b[0, 3] + a[1, 1] * b[1, 3];
        return c;
    }

    public static float[,] MatrixMult231(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        return c;
    }

    public static float[,] MatrixMult232(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1];
        return c;
    }

    public static float[,] MatrixMult233(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2];
        return c;
    }

    public static float[,] MatrixMult234(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3] + a[0, 2] * b[2, 3];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2];
        c[1,3] = a[1, 0] * b[0, 3] + a[1, 1] * b[1, 3] + a[1, 2] * b[2, 3];
        return c;
    }

    public static float[,] MatrixMult241(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        return c;
    }

    public static float[,] MatrixMult242(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1] + a[1, 3] * b[3, 1];
        return c;
    }

    public static float[,] MatrixMult243(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2] + a[0, 3] * b[3, 2];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1] + a[1, 3] * b[3, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2] + a[1, 3] * b[3, 2];
        return c;
    }

    public static float[,] MatrixMult244(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2] + a[0, 3] * b[3, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3] + a[0, 2] * b[2, 3] + a[0, 3] * b[3, 3];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1] + a[1, 3] * b[3, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2] + a[1, 3] * b[3, 2];
        c[1,3] = a[1, 0] * b[0, 3] + a[1, 1] * b[1, 3] + a[1, 2] * b[2, 3] + a[1, 3] * b[3, 3];
        return c;
    }

    public static float[,] MatrixMult311(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[1,0] = a[1, 0] * b[0, 0];
        c[2,0] = a[2, 0] * b[0, 0];
        return c;
    }

    public static float[,] MatrixMult312(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[1,0] = a[1, 0] * b[0, 0];
        c[1,1] = a[1, 0] * b[0, 1];
        c[2,0] = a[2, 0] * b[0, 0];
        c[2,1] = a[2, 0] * b[0, 1];
        return c;
    }

    public static float[,] MatrixMult313(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[0,2] = a[0, 0] * b[0, 2];
        c[1,0] = a[1, 0] * b[0, 0];
        c[1,1] = a[1, 0] * b[0, 1];
        c[1,2] = a[1, 0] * b[0, 2];
        c[2,0] = a[2, 0] * b[0, 0];
        c[2,1] = a[2, 0] * b[0, 1];
        c[2,2] = a[2, 0] * b[0, 2];
        return c;
    }

    public static float[,] MatrixMult314(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[0,2] = a[0, 0] * b[0, 2];
        c[0,3] = a[0, 0] * b[0, 3];
        c[1,0] = a[1, 0] * b[0, 0];
        c[1,1] = a[1, 0] * b[0, 1];
        c[1,2] = a[1, 0] * b[0, 2];
        c[1,3] = a[1, 0] * b[0, 3];
        c[2,0] = a[2, 0] * b[0, 0];
        c[2,1] = a[2, 0] * b[0, 1];
        c[2,2] = a[2, 0] * b[0, 2];
        c[2,3] = a[2, 0] * b[0, 3];
        return c;
    }

    public static float[,] MatrixMult321(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0];
        return c;
    }

    public static float[,] MatrixMult322(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1];
        return c;
    }

    public static float[,] MatrixMult323(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2];
        return c;
    }

    public static float[,] MatrixMult324(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2];
        c[1,3] = a[1, 0] * b[0, 3] + a[1, 1] * b[1, 3];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2];
        c[2,3] = a[2, 0] * b[0, 3] + a[2, 1] * b[1, 3];
        return c;
    }

    public static float[,] MatrixMult331(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0];
        return c;
    }

    public static float[,] MatrixMult332(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1];
        return c;
    }

    public static float[,] MatrixMult333(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2] + a[2, 2] * b[2, 2];
        return c;
    }

    public static float[,] MatrixMult334(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3] + a[0, 2] * b[2, 3];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2];
        c[1,3] = a[1, 0] * b[0, 3] + a[1, 1] * b[1, 3] + a[1, 2] * b[2, 3];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2] + a[2, 2] * b[2, 2];
        c[2,3] = a[2, 0] * b[0, 3] + a[2, 1] * b[1, 3] + a[2, 2] * b[2, 3];
        return c;
    }

    public static float[,] MatrixMult341(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0] + a[2, 3] * b[3, 0];
        return c;
    }

    public static float[,] MatrixMult342(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1] + a[1, 3] * b[3, 1];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0] + a[2, 3] * b[3, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1] + a[2, 3] * b[3, 1];
        return c;
    }

    public static float[,] MatrixMult343(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2] + a[0, 3] * b[3, 2];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1] + a[1, 3] * b[3, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2] + a[1, 3] * b[3, 2];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0] + a[2, 3] * b[3, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1] + a[2, 3] * b[3, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2] + a[2, 2] * b[2, 2] + a[2, 3] * b[3, 2];
        return c;
    }

    public static float[,] MatrixMult344(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2] + a[0, 3] * b[3, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3] + a[0, 2] * b[2, 3] + a[0, 3] * b[3, 3];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1] + a[1, 3] * b[3, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2] + a[1, 3] * b[3, 2];
        c[1,3] = a[1, 0] * b[0, 3] + a[1, 1] * b[1, 3] + a[1, 2] * b[2, 3] + a[1, 3] * b[3, 3];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0] + a[2, 3] * b[3, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1] + a[2, 3] * b[3, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2] + a[2, 2] * b[2, 2] + a[2, 3] * b[3, 2];
        c[2,3] = a[2, 0] * b[0, 3] + a[2, 1] * b[1, 3] + a[2, 2] * b[2, 3] + a[2, 3] * b[3, 3];
        return c;
    }

    public static float[,] MatrixMult411(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[1,0] = a[1, 0] * b[0, 0];
        c[2,0] = a[2, 0] * b[0, 0];
        c[3,0] = a[3, 0] * b[0, 0];
        return c;
    }

    public static float[,] MatrixMult412(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[1,0] = a[1, 0] * b[0, 0];
        c[1,1] = a[1, 0] * b[0, 1];
        c[2,0] = a[2, 0] * b[0, 0];
        c[2,1] = a[2, 0] * b[0, 1];
        c[3,0] = a[3, 0] * b[0, 0];
        c[3,1] = a[3, 0] * b[0, 1];
        return c;
    }

    public static float[,] MatrixMult413(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[0,2] = a[0, 0] * b[0, 2];
        c[1,0] = a[1, 0] * b[0, 0];
        c[1,1] = a[1, 0] * b[0, 1];
        c[1,2] = a[1, 0] * b[0, 2];
        c[2,0] = a[2, 0] * b[0, 0];
        c[2,1] = a[2, 0] * b[0, 1];
        c[2,2] = a[2, 0] * b[0, 2];
        c[3,0] = a[3, 0] * b[0, 0];
        c[3,1] = a[3, 0] * b[0, 1];
        c[3,2] = a[3, 0] * b[0, 2];
        return c;
    }

    public static float[,] MatrixMult414(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0];
        c[0,1] = a[0, 0] * b[0, 1];
        c[0,2] = a[0, 0] * b[0, 2];
        c[0,3] = a[0, 0] * b[0, 3];
        c[1,0] = a[1, 0] * b[0, 0];
        c[1,1] = a[1, 0] * b[0, 1];
        c[1,2] = a[1, 0] * b[0, 2];
        c[1,3] = a[1, 0] * b[0, 3];
        c[2,0] = a[2, 0] * b[0, 0];
        c[2,1] = a[2, 0] * b[0, 1];
        c[2,2] = a[2, 0] * b[0, 2];
        c[2,3] = a[2, 0] * b[0, 3];
        c[3,0] = a[3, 0] * b[0, 0];
        c[3,1] = a[3, 0] * b[0, 1];
        c[3,2] = a[3, 0] * b[0, 2];
        c[3,3] = a[3, 0] * b[0, 3];
        return c;
    }

    public static float[,] MatrixMult421(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0];
        return c;
    }

    public static float[,] MatrixMult422(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0];
        c[3,1] = a[3, 0] * b[0, 1] + a[3, 1] * b[1, 1];
        return c;
    }

    public static float[,] MatrixMult423(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0];
        c[3,1] = a[3, 0] * b[0, 1] + a[3, 1] * b[1, 1];
        c[3,2] = a[3, 0] * b[0, 2] + a[3, 1] * b[1, 2];
        return c;
    }

    public static float[,] MatrixMult424(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2];
        c[1,3] = a[1, 0] * b[0, 3] + a[1, 1] * b[1, 3];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2];
        c[2,3] = a[2, 0] * b[0, 3] + a[2, 1] * b[1, 3];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0];
        c[3,1] = a[3, 0] * b[0, 1] + a[3, 1] * b[1, 1];
        c[3,2] = a[3, 0] * b[0, 2] + a[3, 1] * b[1, 2];
        c[3,3] = a[3, 0] * b[0, 3] + a[3, 1] * b[1, 3];
        return c;
    }

    public static float[,] MatrixMult431(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0] + a[3, 2] * b[2, 0];
        return c;
    }

    public static float[,] MatrixMult432(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0] + a[3, 2] * b[2, 0];
        c[3,1] = a[3, 0] * b[0, 1] + a[3, 1] * b[1, 1] + a[3, 2] * b[2, 1];
        return c;
    }

    public static float[,] MatrixMult433(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2] + a[2, 2] * b[2, 2];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0] + a[3, 2] * b[2, 0];
        c[3,1] = a[3, 0] * b[0, 1] + a[3, 1] * b[1, 1] + a[3, 2] * b[2, 1];
        c[3,2] = a[3, 0] * b[0, 2] + a[3, 1] * b[1, 2] + a[3, 2] * b[2, 2];
        return c;
    }

    public static float[,] MatrixMult434(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3] + a[0, 2] * b[2, 3];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2];
        c[1,3] = a[1, 0] * b[0, 3] + a[1, 1] * b[1, 3] + a[1, 2] * b[2, 3];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2] + a[2, 2] * b[2, 2];
        c[2,3] = a[2, 0] * b[0, 3] + a[2, 1] * b[1, 3] + a[2, 2] * b[2, 3];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0] + a[3, 2] * b[2, 0];
        c[3,1] = a[3, 0] * b[0, 1] + a[3, 1] * b[1, 1] + a[3, 2] * b[2, 1];
        c[3,2] = a[3, 0] * b[0, 2] + a[3, 1] * b[1, 2] + a[3, 2] * b[2, 2];
        c[3,3] = a[3, 0] * b[0, 3] + a[3, 1] * b[1, 3] + a[3, 2] * b[2, 3];
        return c;
    }

    public static float[,] MatrixMult441(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0] + a[2, 3] * b[3, 0];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0] + a[3, 2] * b[2, 0] + a[3, 3] * b[3, 0];
        return c;
    }

    public static float[,] MatrixMult442(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1] + a[1, 3] * b[3, 1];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0] + a[2, 3] * b[3, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1] + a[2, 3] * b[3, 1];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0] + a[3, 2] * b[2, 0] + a[3, 3] * b[3, 0];
        c[3,1] = a[3, 0] * b[0, 1] + a[3, 1] * b[1, 1] + a[3, 2] * b[2, 1] + a[3, 3] * b[3, 1];
        return c;
    }

    public static float[,] MatrixMult443(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2] + a[0, 3] * b[3, 2];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1] + a[1, 3] * b[3, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2] + a[1, 3] * b[3, 2];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0] + a[2, 3] * b[3, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1] + a[2, 3] * b[3, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2] + a[2, 2] * b[2, 2] + a[2, 3] * b[3, 2];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0] + a[3, 2] * b[2, 0] + a[3, 3] * b[3, 0];
        c[3,1] = a[3, 0] * b[0, 1] + a[3, 1] * b[1, 1] + a[3, 2] * b[2, 1] + a[3, 3] * b[3, 1];
        c[3,2] = a[3, 0] * b[0, 2] + a[3, 1] * b[1, 2] + a[3, 2] * b[2, 2] + a[3, 3] * b[3, 2];
        return c;
    }

    public static float[,] MatrixMult444(float[,] a, float[,] b, float[,] c)
    {
        c[0,0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0] + a[0, 2] * b[2, 0] + a[0, 3] * b[3, 0];
        c[0,1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1] + a[0, 2] * b[2, 1] + a[0, 3] * b[3, 1];
        c[0,2] = a[0, 0] * b[0, 2] + a[0, 1] * b[1, 2] + a[0, 2] * b[2, 2] + a[0, 3] * b[3, 2];
        c[0,3] = a[0, 0] * b[0, 3] + a[0, 1] * b[1, 3] + a[0, 2] * b[2, 3] + a[0, 3] * b[3, 3];
        c[1,0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0] + a[1, 2] * b[2, 0] + a[1, 3] * b[3, 0];
        c[1,1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1] + a[1, 2] * b[2, 1] + a[1, 3] * b[3, 1];
        c[1,2] = a[1, 0] * b[0, 2] + a[1, 1] * b[1, 2] + a[1, 2] * b[2, 2] + a[1, 3] * b[3, 2];
        c[1,3] = a[1, 0] * b[0, 3] + a[1, 1] * b[1, 3] + a[1, 2] * b[2, 3] + a[1, 3] * b[3, 3];
        c[2,0] = a[2, 0] * b[0, 0] + a[2, 1] * b[1, 0] + a[2, 2] * b[2, 0] + a[2, 3] * b[3, 0];
        c[2,1] = a[2, 0] * b[0, 1] + a[2, 1] * b[1, 1] + a[2, 2] * b[2, 1] + a[2, 3] * b[3, 1];
        c[2,2] = a[2, 0] * b[0, 2] + a[2, 1] * b[1, 2] + a[2, 2] * b[2, 2] + a[2, 3] * b[3, 2];
        c[2,3] = a[2, 0] * b[0, 3] + a[2, 1] * b[1, 3] + a[2, 2] * b[2, 3] + a[2, 3] * b[3, 3];
        c[3,0] = a[3, 0] * b[0, 0] + a[3, 1] * b[1, 0] + a[3, 2] * b[2, 0] + a[3, 3] * b[3, 0];
        c[3,1] = a[3, 0] * b[0, 1] + a[3, 1] * b[1, 1] + a[3, 2] * b[2, 1] + a[3, 3] * b[3, 1];
        c[3,2] = a[3, 0] * b[0, 2] + a[3, 1] * b[1, 2] + a[3, 2] * b[2, 2] + a[3, 3] * b[3, 2];
        c[3,3] = a[3, 0] * b[0, 3] + a[3, 1] * b[1, 3] + a[3, 2] * b[2, 3] + a[3, 3] * b[3, 3];
        return c;
    }

    public static Func<float[,], float[,], float[,], float[,]> Get(int m, int n, int p)
    {
        if (m < 1 || m > 4) throw new ArgumentOutOfRangeException(nameof(m));
        if (n < 1 || n > 4) throw new ArgumentOutOfRangeException(nameof(n));
        if (p < 1 || p > 4) throw new ArgumentOutOfRangeException(nameof(p));

        var funcs = new[]
        {
            MatrixMult111, MatrixMult112, MatrixMult113, MatrixMult114,
            MatrixMult121, MatrixMult122, MatrixMult123, MatrixMult124,
            MatrixMult131, MatrixMult132, MatrixMult133, MatrixMult134,
            MatrixMult141, MatrixMult142, MatrixMult143, MatrixMult144,
            MatrixMult211, MatrixMult212, MatrixMult213, MatrixMult214,
            MatrixMult221, MatrixMult222, MatrixMult223, MatrixMult224,
            MatrixMult231, MatrixMult232, MatrixMult233, MatrixMult234,
            MatrixMult241, MatrixMult242, MatrixMult243, MatrixMult244,
            MatrixMult311, MatrixMult312, MatrixMult313, MatrixMult314,
            MatrixMult321, MatrixMult322, MatrixMult323, MatrixMult324,
            MatrixMult331, MatrixMult332, MatrixMult333, MatrixMult334,
            MatrixMult341, MatrixMult342, MatrixMult343, MatrixMult344,
            MatrixMult411, MatrixMult412, MatrixMult413, MatrixMult414,
            MatrixMult421, MatrixMult422, MatrixMult423, MatrixMult424,
            MatrixMult431, MatrixMult432, MatrixMult433, MatrixMult434,
            MatrixMult441, MatrixMult442, MatrixMult443, MatrixMult444,
        };
        return funcs[16 * (m-1) + 4 * (n-1) + (p-1)];
    }
}

// The following script was used to generate this file:
//
// import os.path
//
// dirname = os.path.dirname(__file__)
// outpath = os.path.join(dirname, 'MatrixMultPrebuilts.cs')
//
// MAX = 4
//
// with open(outpath, 'w') as f:
//     f.write('using System;\n')
//     f.write('\n')
//     f.write('namespace MetaphysicsIndustries.Solus.Compiler;\n')
//     f.write('\n')
//     f.write('public static class MatrixMultPrebuilts\n')
//     f.write('{\n')
//     f.write('    // c = a * b\n')
//     f.write('    // a is a MxN matrix, b is NxP, c is MxP\n')
//     f.write('\n')
//     for i in range(MAX):
//         for j in range(MAX):
//             for k in range(MAX):
//                 f.write(f'    public static float[,] MatrixMult{i+1}{j+1}{k+1}(float[,] a, float[,] b, float[,] c)\n')
//                 f.write('    {\n')
//                 for ii in range(i+1):
//                     for kk in range(k+1):
//                         f.write(f'        c[{ii},{kk}] = ')
//                         for jj in range(j+1):
//                             if jj != 0:
//                                 f.write(' + ')
//                             f.write(f'a[{ii}, {jj}] * b[{jj}, {kk}]')
//                         f.write(';\n')
//                 f.write('        return c;\n')
//                 f.write('    }\n')
//                 f.write('\n')
//
//     f.write(f'    public static Func<float[,], float[,], float[,], float[,]> Get(int m, int n, int p)\n')
//     f.write('    {\n')
//     f.write(f'        if (m < 1 || m > {MAX}) throw new ArgumentOutOfRangeException(nameof(m));\n')
//     f.write(f'        if (n < 1 || n > {MAX}) throw new ArgumentOutOfRangeException(nameof(n));\n')
//     f.write(f'        if (p < 1 || p > {MAX}) throw new ArgumentOutOfRangeException(nameof(p));\n')
//     f.write('\n')
//     f.write('        var funcs = new[]\n')
//     f.write('        {\n')
//     for m in range(MAX):
//         for n in range(MAX):
//             f.write(f'           ')
//             for p in range(MAX):
//                 f.write(f' MatrixMult{m+1}{n+1}{p+1},')
//             f.write('\n')
//     f.write('        };\n')
//     f.write(f'        return funcs[{MAX*MAX} * (m-1) + {MAX} * (n-1) + (p-1)];\n')
//     f.write('    }\n')
//
//     f.write('}\n')
//
//     f.write('\n')
//     f.write('// The following script was used to generate this file:\n')
//     f.write('//\n')
//     for line in open(__file__):
//         f.write(f'// {line}')
