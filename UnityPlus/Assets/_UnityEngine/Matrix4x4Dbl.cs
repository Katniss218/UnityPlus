using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine
{
    [StructLayout( LayoutKind.Sequential )]
    [Serializable]
    public struct Matrix4x4Dbl : IEquatable<Matrix4x4Dbl>, IFormattable
    {
        // Memory layout (column-major, matching UnityEngine.Matrix4x4):
        //
        //                col no (=horiz)
        //               |  0   1   2   3
        //            ---+----------------
        // row no     0  | m00 m01 m02 m03
        // (=vert)    1  | m10 m11 m12 m13
        //            2  | m20 m21 m22 m23
        //            3  | m30 m31 m32 m33
        //
        // Sequential fields in memory:
        // m00, m10, m20, m30,  m01, m11, m21, m31,  m02, m12, m22, m32,  m03, m13, m23, m33

        public double m00;
        public double m10;
        public double m20;
        public double m30;

        public double m01;
        public double m11;
        public double m21;
        public double m31;

        public double m02;
        public double m12;
        public double m22;
        public double m32;

        public double m03;
        public double m13;
        public double m23;
        public double m33;

        private static readonly Matrix4x4Dbl zeroMatrix = new Matrix4x4Dbl(
            0.0, 0.0, 0.0, 0.0,
            0.0, 0.0, 0.0, 0.0,
            0.0, 0.0, 0.0, 0.0,
            0.0, 0.0, 0.0, 0.0 );

        private static readonly Matrix4x4Dbl identityMatrix = new Matrix4x4Dbl(
            1.0, 0.0, 0.0, 0.0,
            0.0, 1.0, 0.0, 0.0,
            0.0, 0.0, 1.0, 0.0,
            0.0, 0.0, 0.0, 1.0 );

        public static Matrix4x4Dbl zero => zeroMatrix;
        public static Matrix4x4Dbl identity => identityMatrix;

        public Matrix4x4Dbl( Vector4Dbl column0, Vector4Dbl column1, Vector4Dbl column2, Vector4Dbl column3 )
        {
            m00 = column0.x; m01 = column1.x; m02 = column2.x; m03 = column3.x;
            m10 = column0.y; m11 = column1.y; m12 = column2.y; m13 = column3.y;
            m20 = column0.z; m21 = column1.z; m22 = column2.z; m23 = column3.z;
            m30 = column0.w; m31 = column1.w; m32 = column2.w; m33 = column3.w;
        }

        public Matrix4x4Dbl(
            double m00, double m01, double m02, double m03,
            double m10, double m11, double m12, double m13,
            double m20, double m21, double m22, double m23,
            double m30, double m31, double m32, double m33 )
        {
            this.m00 = m00; this.m01 = m01; this.m02 = m02; this.m03 = m03;
            this.m10 = m10; this.m11 = m11; this.m12 = m12; this.m13 = m13;
            this.m20 = m20; this.m21 = m21; this.m22 = m22; this.m23 = m23;
            this.m30 = m30; this.m31 = m31; this.m32 = m32; this.m33 = m33;
        }

        public double this[int row, int column]
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get
            {
                if( (uint)row >= 4 || (uint)column >= 4 )
                    throw new IndexOutOfRangeException( "Invalid matrix index!" );
                return this[row + column * 4];
            }
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            set
            {
                if( (uint)row >= 4 || (uint)column >= 4 )
                    throw new IndexOutOfRangeException( "Invalid matrix index!" );
                this[row + column * 4] = value;
            }
        }

        public double this[int index]
        {
            get
            {
                return index switch
                {
                    0 => m00,
                    1 => m10,
                    2 => m20,
                    3 => m30,
                    4 => m01,
                    5 => m11,
                    6 => m21,
                    7 => m31,
                    8 => m02,
                    9 => m12,
                    10 => m22,
                    11 => m32,
                    12 => m03,
                    13 => m13,
                    14 => m23,
                    15 => m33,
                    _ => throw new IndexOutOfRangeException( "Invalid matrix index!" )
                };
            }
            set
            {
                switch( index )
                {
                    case 0: m00 = value; break;
                    case 1: m10 = value; break;
                    case 2: m20 = value; break;
                    case 3: m30 = value; break;
                    case 4: m01 = value; break;
                    case 5: m11 = value; break;
                    case 6: m21 = value; break;
                    case 7: m31 = value; break;
                    case 8: m02 = value; break;
                    case 9: m12 = value; break;
                    case 10: m22 = value; break;
                    case 11: m32 = value; break;
                    case 12: m03 = value; break;
                    case 13: m13 = value; break;
                    case 14: m23 = value; break;
                    case 15: m33 = value; break;
                    default: throw new IndexOutOfRangeException( "Invalid matrix index!" );
                }
            }
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector4Dbl GetColumn( int index )
        {
            return index switch
            {
                0 => new Vector4Dbl( m00, m10, m20, m30 ),
                1 => new Vector4Dbl( m01, m11, m21, m31 ),
                2 => new Vector4Dbl( m02, m12, m22, m32 ),
                3 => new Vector4Dbl( m03, m13, m23, m33 ),
                _ => throw new IndexOutOfRangeException( "Invalid column index!" )
            };
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void SetColumn( int index, Vector4Dbl column )
        {
            this[0, index] = column.x;
            this[1, index] = column.y;
            this[2, index] = column.z;
            this[3, index] = column.w;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector4Dbl GetRow( int index )
        {
            return index switch
            {
                0 => new Vector4Dbl( m00, m01, m02, m03 ),
                1 => new Vector4Dbl( m10, m11, m12, m13 ),
                2 => new Vector4Dbl( m20, m21, m22, m23 ),
                3 => new Vector4Dbl( m30, m31, m32, m33 ),
                _ => throw new IndexOutOfRangeException( "Invalid row index!" )
            };
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void SetRow( int index, Vector4Dbl row )
        {
            this[index, 0] = row.x;
            this[index, 1] = row.y;
            this[index, 2] = row.z;
            this[index, 3] = row.w;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector3Dbl GetPosition() => new Vector3Dbl( m03, m13, m23 );

        public bool isIdentity =>
            m00 == 1.0 && m01 == 0.0 && m02 == 0.0 && m03 == 0.0 &&
            m10 == 0.0 && m11 == 1.0 && m12 == 0.0 && m13 == 0.0 &&
            m20 == 0.0 && m21 == 0.0 && m22 == 1.0 && m23 == 0.0 &&
            m30 == 0.0 && m31 == 0.0 && m32 == 0.0 && m33 == 1.0;

        public double determinant => Determinant( this );
        public Matrix4x4Dbl transpose => Transpose( this );
        public Matrix4x4Dbl inverse => Inverse( this );
        public QuaternionDbl rotation => GetRotation();
        public Vector3Dbl lossyScale => GetLossyScale();

        public static Matrix4x4Dbl Transpose( Matrix4x4Dbl matrix )
        {
            return new Matrix4x4Dbl(
                matrix.m00, matrix.m10, matrix.m20, matrix.m30,
                matrix.m01, matrix.m11, matrix.m21, matrix.m31,
                matrix.m02, matrix.m12, matrix.m22, matrix.m32,
                matrix.m03, matrix.m13, matrix.m23, matrix.m33 );
        }

        public static double Determinant( Matrix4x4Dbl matrix )
        {
            double _00 = matrix.m00, _01 = matrix.m01, _02 = matrix.m02, _03 = matrix.m03;
            double _10 = matrix.m10, _11 = matrix.m11, _12 = matrix.m12, _13 = matrix.m13;
            double _20 = matrix.m20, _21 = matrix.m21, _22 = matrix.m22, _23 = matrix.m23;
            double _30 = matrix.m30, _31 = matrix.m31, _32 = matrix.m32, _33 = matrix.m33;

            double kp_lo = (_22 * _33) - (_23 * _32);
            double jp_ln = (_21 * _33) - (_23 * _31);
            double jo_kn = (_21 * _32) - (_22 * _31);
            double ip_lm = (_20 * _33) - (_23 * _30);
            double io_km = (_20 * _32) - (_22 * _30);
            double in_jm = (_20 * _31) - (_21 * _30);

            double a11 = +(_11 * kp_lo - _12 * jp_ln + _13 * jo_kn);
            double a12 = -(_10 * kp_lo - _12 * ip_lm + _13 * io_km);
            double a13 = +(_10 * jp_ln - _11 * ip_lm + _13 * in_jm);
            double a14 = -(_10 * jo_kn - _11 * io_km + _12 * in_jm);

            return (_00 * a11) + (_01 * a12) + (_02 * a13) + (_03 * a14);
        }

        public static Matrix4x4Dbl Inverse( Matrix4x4Dbl matrix )
        {
            double _00 = matrix.m00, _01 = matrix.m01, _02 = matrix.m02, _03 = matrix.m03;
            double _10 = matrix.m10, _11 = matrix.m11, _12 = matrix.m12, _13 = matrix.m13;
            double _20 = matrix.m20, _21 = matrix.m21, _22 = matrix.m22, _23 = matrix.m23;
            double _30 = matrix.m30, _31 = matrix.m31, _32 = matrix.m32, _33 = matrix.m33;

            double kp_lo = (_22 * _33) - (_23 * _32);
            double jp_ln = (_21 * _33) - (_23 * _31);
            double jo_kn = (_21 * _32) - (_22 * _31);
            double ip_lm = (_20 * _33) - (_23 * _30);
            double io_km = (_20 * _32) - (_22 * _30);
            double in_jm = (_20 * _31) - (_21 * _30);

            double a11 = +(_11 * kp_lo - _12 * jp_ln + _13 * jo_kn);
            double a12 = -(_10 * kp_lo - _12 * ip_lm + _13 * io_km);
            double a13 = +(_10 * jp_ln - _11 * ip_lm + _13 * in_jm);
            double a14 = -(_10 * jo_kn - _11 * io_km + _12 * in_jm);

            double det = (_00 * a11) + (_01 * a12) + (_02 * a13) + (_03 * a14);
            if( Math.Abs( det ) <= double.Epsilon )
                throw new InvalidOperationException( "Matrix is not invertible." );

            double invDet = 1.0 / det;

            double gp_ho = _12 * _33 - _13 * _32;
            double fp_hn = _11 * _33 - _13 * _31;
            double fo_gn = _11 * _32 - _12 * _31;
            double ep_hm = _10 * _33 - _13 * _30;
            double eo_gm = _10 * _32 - _12 * _30;
            double en_fm = _10 * _31 - _11 * _30;

            double gl_hk = _12 * _23 - _13 * _22;
            double fl_hj = _11 * _23 - _13 * _21;
            double fk_gj = _11 * _22 - _12 * _21;
            double el_hi = _10 * _23 - _13 * _20;
            double ek_gi = _10 * _22 - _12 * _20;
            double ej_fi = _10 * _21 - _11 * _20;

            return new Matrix4x4Dbl(
                a11 * invDet, -(_01 * kp_lo - _02 * jp_ln + _03 * jo_kn) * invDet, +(_01 * gp_ho - _02 * fp_hn + _03 * fo_gn) * invDet, -(_01 * gl_hk - _02 * fl_hj + _03 * fk_gj) * invDet,
                a12 * invDet, +(_00 * kp_lo - _02 * ip_lm + _03 * io_km) * invDet, -(_00 * gp_ho - _02 * ep_hm + _03 * eo_gm) * invDet, +(_00 * gl_hk - _02 * el_hi + _03 * ek_gi) * invDet,
                a13 * invDet, -(_00 * jp_ln - _01 * ip_lm + _03 * in_jm) * invDet, +(_00 * fp_hn - _01 * ep_hm + _03 * en_fm) * invDet, -(_00 * fl_hj - _01 * el_hi + _03 * ej_fi) * invDet,
                a14 * invDet, +(_00 * jo_kn - _01 * io_km + _02 * in_jm) * invDet, -(_00 * fo_gn - _01 * eo_gm + _02 * en_fm) * invDet, +(_00 * fk_gj - _01 * ek_gi + _02 * ej_fi) * invDet );
        }

        public static bool Inverse3DAffine( Matrix4x4Dbl input, ref Matrix4x4Dbl result )
        {
            if( input.m30 != 0.0 || input.m31 != 0.0 || input.m32 != 0.0 || input.m33 != 1.0 )
                return false;

            double c00 = input.m11 * input.m22 - input.m12 * input.m21;
            double c10 = input.m12 * input.m20 - input.m10 * input.m22;
            double c20 = input.m10 * input.m21 - input.m11 * input.m20;

            double det = input.m00 * c00 + input.m01 * c10 + input.m02 * c20;
            if( Math.Abs( det ) <= double.Epsilon )
                return false;

            double invDet = 1.0 / det;

            result.m00 = c00 * invDet;
            result.m01 = (input.m02 * input.m21 - input.m01 * input.m22) * invDet;
            result.m02 = (input.m01 * input.m12 - input.m02 * input.m11) * invDet;

            result.m10 = c10 * invDet;
            result.m11 = (input.m00 * input.m22 - input.m02 * input.m20) * invDet;
            result.m12 = (input.m02 * input.m10 - input.m00 * input.m12) * invDet;

            result.m20 = c20 * invDet;
            result.m21 = (input.m01 * input.m20 - input.m00 * input.m21) * invDet;
            result.m22 = (input.m00 * input.m11 - input.m01 * input.m10) * invDet;

            result.m03 = -(result.m00 * input.m03 + result.m01 * input.m13 + result.m02 * input.m23);
            result.m13 = -(result.m10 * input.m03 + result.m11 * input.m13 + result.m12 * input.m23);
            result.m23 = -(result.m20 * input.m03 + result.m21 * input.m13 + result.m22 * input.m23);

            result.m30 = 0.0;
            result.m31 = 0.0;
            result.m32 = 0.0;
            result.m33 = 1.0;

            return true;
        }

        public static Matrix4x4Dbl Add( Matrix4x4Dbl lhs, Matrix4x4Dbl rhs )
        {
            return new Matrix4x4Dbl(
                lhs.m00 + rhs.m00, lhs.m01 + rhs.m01, lhs.m02 + rhs.m02, lhs.m03 + rhs.m03,
                lhs.m10 + rhs.m10, lhs.m11 + rhs.m11, lhs.m12 + rhs.m12, lhs.m13 + rhs.m13,
                lhs.m20 + rhs.m20, lhs.m21 + rhs.m21, lhs.m22 + rhs.m22, lhs.m23 + rhs.m23,
                lhs.m30 + rhs.m30, lhs.m31 + rhs.m31, lhs.m32 + rhs.m32, lhs.m33 + rhs.m33 );
        }

        public static Matrix4x4Dbl Subtract( Matrix4x4Dbl lhs, Matrix4x4Dbl rhs )
        {
            return new Matrix4x4Dbl(
                lhs.m00 - rhs.m00, lhs.m01 - rhs.m01, lhs.m02 - rhs.m02, lhs.m03 - rhs.m03,
                lhs.m10 - rhs.m10, lhs.m11 - rhs.m11, lhs.m12 - rhs.m12, lhs.m13 - rhs.m13,
                lhs.m20 - rhs.m20, lhs.m21 - rhs.m21, lhs.m22 - rhs.m22, lhs.m23 - rhs.m23,
                lhs.m30 - rhs.m30, lhs.m31 - rhs.m31, lhs.m32 - rhs.m32, lhs.m33 - rhs.m33 );
        }

        public static Matrix4x4Dbl Multiply( Matrix4x4Dbl lhs, Matrix4x4Dbl rhs )
        {
            Matrix4x4Dbl res;
            res.m00 = lhs.m00 * rhs.m00 + lhs.m01 * rhs.m10 + lhs.m02 * rhs.m20 + lhs.m03 * rhs.m30;
            res.m01 = lhs.m00 * rhs.m01 + lhs.m01 * rhs.m11 + lhs.m02 * rhs.m21 + lhs.m03 * rhs.m31;
            res.m02 = lhs.m00 * rhs.m02 + lhs.m01 * rhs.m12 + lhs.m02 * rhs.m22 + lhs.m03 * rhs.m32;
            res.m03 = lhs.m00 * rhs.m03 + lhs.m01 * rhs.m13 + lhs.m02 * rhs.m23 + lhs.m03 * rhs.m33;

            res.m10 = lhs.m10 * rhs.m00 + lhs.m11 * rhs.m10 + lhs.m12 * rhs.m20 + lhs.m13 * rhs.m30;
            res.m11 = lhs.m10 * rhs.m01 + lhs.m11 * rhs.m11 + lhs.m12 * rhs.m21 + lhs.m13 * rhs.m31;
            res.m12 = lhs.m10 * rhs.m02 + lhs.m11 * rhs.m12 + lhs.m12 * rhs.m22 + lhs.m13 * rhs.m32;
            res.m13 = lhs.m10 * rhs.m03 + lhs.m11 * rhs.m13 + lhs.m12 * rhs.m23 + lhs.m13 * rhs.m33;

            res.m20 = lhs.m20 * rhs.m00 + lhs.m21 * rhs.m10 + lhs.m22 * rhs.m20 + lhs.m23 * rhs.m30;
            res.m21 = lhs.m20 * rhs.m01 + lhs.m21 * rhs.m11 + lhs.m22 * rhs.m21 + lhs.m23 * rhs.m31;
            res.m22 = lhs.m20 * rhs.m02 + lhs.m21 * rhs.m12 + lhs.m22 * rhs.m22 + lhs.m23 * rhs.m32;
            res.m23 = lhs.m20 * rhs.m03 + lhs.m21 * rhs.m13 + lhs.m22 * rhs.m23 + lhs.m23 * rhs.m33;

            res.m30 = lhs.m30 * rhs.m00 + lhs.m31 * rhs.m10 + lhs.m32 * rhs.m20 + lhs.m33 * rhs.m30;
            res.m31 = lhs.m30 * rhs.m01 + lhs.m31 * rhs.m11 + lhs.m32 * rhs.m21 + lhs.m33 * rhs.m31;
            res.m32 = lhs.m30 * rhs.m02 + lhs.m31 * rhs.m12 + lhs.m32 * rhs.m22 + lhs.m33 * rhs.m32;
            res.m33 = lhs.m30 * rhs.m03 + lhs.m31 * rhs.m13 + lhs.m32 * rhs.m23 + lhs.m33 * rhs.m33;
            return res;
        }

        public static Matrix4x4Dbl Multiply( Matrix4x4Dbl m, double s )
        {
            return new Matrix4x4Dbl(
                m.m00 * s, m.m01 * s, m.m02 * s, m.m03 * s,
                m.m10 * s, m.m11 * s, m.m12 * s, m.m13 * s,
                m.m20 * s, m.m21 * s, m.m22 * s, m.m23 * s,
                m.m30 * s, m.m31 * s, m.m32 * s, m.m33 * s );
        }

        public static Matrix4x4Dbl Rotate( QuaternionDbl rotation )
        {
            double x2 = rotation.x * 2.0;
            double y2 = rotation.y * 2.0;
            double z2 = rotation.z * 2.0;
            double xx2 = rotation.x * x2;
            double yy2 = rotation.y * y2;
            double zz2 = rotation.z * z2;
            double xy2 = rotation.x * y2;
            double xz2 = rotation.x * z2;
            double yz2 = rotation.y * z2;
            double wx2 = rotation.w * x2;
            double wy2 = rotation.w * y2;
            double wz2 = rotation.w * z2;

            return new Matrix4x4Dbl(
                1.0 - (yy2 + zz2), xy2 - wz2, xz2 + wy2, 0.0,
                xy2 + wz2, 1.0 - (xx2 + zz2), yz2 - wx2, 0.0,
                xz2 - wy2, yz2 + wx2, 1.0 - (xx2 + yy2), 0.0,
                0.0, 0.0, 0.0, 1.0 );
        }

        public static Matrix4x4Dbl Scale( Vector3Dbl vector )
        {
            return new Matrix4x4Dbl(
                vector.x, 0.0, 0.0, 0.0,
                0.0, vector.y, 0.0, 0.0,
                0.0, 0.0, vector.z, 0.0,
                0.0, 0.0, 0.0, 1.0 );
        }

        public static Matrix4x4Dbl Translate( Vector3Dbl vector )
        {
            return new Matrix4x4Dbl(
                1.0, 0.0, 0.0, vector.x,
                0.0, 1.0, 0.0, vector.y,
                0.0, 0.0, 1.0, vector.z,
                0.0, 0.0, 0.0, 1.0 );
        }

        public static Matrix4x4Dbl TRS( Vector3Dbl pos, QuaternionDbl q, Vector3Dbl s )
        {
            Matrix4x4Dbl m = Rotate( q );
            m.m00 *= s.x; m.m10 *= s.x; m.m20 *= s.x;
            m.m01 *= s.y; m.m11 *= s.y; m.m21 *= s.y;
            m.m02 *= s.z; m.m12 *= s.z; m.m22 *= s.z;
            m.m03 = pos.x;
            m.m13 = pos.y;
            m.m23 = pos.z;
            return m;
        }

        public void SetTRS( Vector3Dbl pos, QuaternionDbl q, Vector3Dbl s )
        {
            this = TRS( pos, q, s );
        }

        public bool ValidTRS()
        {
            if( m30 != 0.0 || m31 != 0.0 || m32 != 0.0 || m33 != 1.0 )
                return false;

            for( int i = 0; i < 16; i++ )
            {
                double v = this[i];
                if( double.IsNaN( v ) || double.IsInfinity( v ) )
                    return false;
            }

            return true;
        }

        public static Matrix4x4Dbl Ortho( double left, double right, double bottom, double top, double zNear, double zFar )
        {
            Matrix4x4Dbl m = zeroMatrix;
            m.m00 = 2.0 / (right - left);
            m.m11 = 2.0 / (top - bottom);
            m.m22 = -2.0 / (zFar - zNear);
            m.m03 = -(right + left) / (right - left);
            m.m13 = -(top + bottom) / (top - bottom);
            m.m23 = -(zFar + zNear) / (zFar - zNear);
            m.m33 = 1.0;
            return m;
        }

        public static Matrix4x4Dbl Frustum( double left, double right, double bottom, double top, double zNear, double zFar )
        {
            Matrix4x4Dbl m = zeroMatrix;
            m.m00 = (2.0 * zNear) / (right - left);
            m.m11 = (2.0 * zNear) / (top - bottom);
            m.m02 = (right + left) / (right - left);
            m.m12 = (top + bottom) / (top - bottom);
            m.m22 = -(zFar + zNear) / (zFar - zNear);
            m.m32 = -1.0;
            m.m23 = -(2.0 * zFar * zNear) / (zFar - zNear);
            return m;
        }

        public static Matrix4x4Dbl Perspective( double fov, double aspect, double zNear, double zFar )
        {
            double rad = fov * (Math.PI / 180.0);
            double cotangent = 1.0 / Math.Tan( rad * 0.5 );

            Matrix4x4Dbl m = zeroMatrix;
            m.m00 = cotangent / aspect;
            m.m11 = cotangent;
            m.m22 = -(zFar + zNear) / (zFar - zNear);
            m.m32 = -1.0;
            m.m23 = -(2.0 * zFar * zNear) / (zFar - zNear);
            return m;
        }

        public static Matrix4x4Dbl LookAt( Vector3Dbl from, Vector3Dbl to, Vector3Dbl up )
        {
            double zx = to.x - from.x;
            double zy = to.y - from.y;
            double zz = to.z - from.z;
            double zLen = Math.Sqrt( zx * zx + zy * zy + zz * zz );
            if( zLen <= double.Epsilon )
                return Translate( from );

            zx /= zLen; zy /= zLen; zz /= zLen;

            // Left-handed basis matching UnityEngine.Matrix4x4.LookAt: x = normalize(up x z)
            double xx = up.y * zz - up.z * zy;
            double xy = up.z * zx - up.x * zz;
            double xz = up.x * zy - up.y * zx;
            double xLen = Math.Sqrt( xx * xx + xy * xy + xz * xz );
            if( xLen <= double.Epsilon )
                return Translate( from );

            xx /= xLen; xy /= xLen; xz /= xLen;

            // y = z x x
            double yx = zy * xz - zz * xy;
            double yy = zz * xx - zx * xz;
            double yz = zx * xy - zy * xx;

            return new Matrix4x4Dbl(
                xx, yx, zx, from.x,
                xy, yy, zy, from.y,
                xz, yz, zz, from.z,
                0.0, 0.0, 0.0, 1.0 );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector3Dbl MultiplyPoint( Vector3Dbl point )
        {
            Vector3Dbl res;
            res.x = m00 * point.x + m01 * point.y + m02 * point.z + m03;
            res.y = m10 * point.x + m11 * point.y + m12 * point.z + m13;
            res.z = m20 * point.x + m21 * point.y + m22 * point.z + m23;
            double w = m30 * point.x + m31 * point.y + m32 * point.z + m33;
            double invW = 1.0 / w;
            res.x *= invW;
            res.y *= invW;
            res.z *= invW;
            return res;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector3Dbl MultiplyPoint3x4( Vector3Dbl point )
        {
            return new Vector3Dbl(
                m00 * point.x + m01 * point.y + m02 * point.z + m03,
                m10 * point.x + m11 * point.y + m12 * point.z + m13,
                m20 * point.x + m21 * point.y + m22 * point.z + m23 );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector3Dbl MultiplyVector( Vector3Dbl vector )
        {
            return new Vector3Dbl(
                m00 * vector.x + m01 * vector.y + m02 * vector.z,
                m10 * vector.x + m11 * vector.y + m12 * vector.z,
                m20 * vector.x + m21 * vector.y + m22 * vector.z );
        }

        private Vector3Dbl GetLossyScale()
        {
            double sx = Math.Sqrt( m00 * m00 + m10 * m10 + m20 * m20 );
            double sy = Math.Sqrt( m01 * m01 + m11 * m11 + m21 * m21 );
            double sz = Math.Sqrt( m02 * m02 + m12 * m12 + m22 * m22 );

            double det3 = m00 * (m11 * m22 - m12 * m21)
                        - m01 * (m10 * m22 - m12 * m20)
                        + m02 * (m10 * m21 - m11 * m20);
            if( det3 < 0.0 )
                sx = -sx;

            return new Vector3Dbl( sx, sy, sz );
        }

        private QuaternionDbl GetRotation()
        {
            Vector3Dbl scale = GetLossyScale();
            if( Math.Abs( scale.x ) <= double.Epsilon ||
                Math.Abs( scale.y ) <= double.Epsilon ||
                Math.Abs( scale.z ) <= double.Epsilon )
            {
                return new QuaternionDbl( 0.0, 0.0, 0.0, 1.0 );
            }

            double invSx = 1.0 / scale.x;
            double invSy = 1.0 / scale.y;
            double invSz = 1.0 / scale.z;

            double r00 = m00 * invSx, r01 = m01 * invSy, r02 = m02 * invSz;
            double r10 = m10 * invSx, r11 = m11 * invSy, r12 = m12 * invSz;
            double r20 = m20 * invSx, r21 = m21 * invSy, r22 = m22 * invSz;

            QuaternionDbl q;
            double trace = r00 + r11 + r22;
            if( trace > 0.0 )
            {
                double s = 0.5 / Math.Sqrt( trace + 1.0 );
                q = new QuaternionDbl(
                    (r21 - r12) * s,
                    (r02 - r20) * s,
                    (r10 - r01) * s,
                    0.25 / s );
            }
            else if( r00 > r11 && r00 > r22 )
            {
                double s = 2.0 * Math.Sqrt( 1.0 + r00 - r11 - r22 );
                q = new QuaternionDbl(
                    0.25 * s,
                    (r01 + r10) / s,
                    (r02 + r20) / s,
                    (r21 - r12) / s );
            }
            else if( r11 > r22 )
            {
                double s = 2.0 * Math.Sqrt( 1.0 + r11 - r00 - r22 );
                q = new QuaternionDbl(
                    (r01 + r10) / s,
                    0.25 * s,
                    (r12 + r21) / s,
                    (r02 - r20) / s );
            }
            else
            {
                double s = 2.0 * Math.Sqrt( 1.0 + r22 - r00 - r11 );
                q = new QuaternionDbl(
                    (r02 + r20) / s,
                    (r12 + r21) / s,
                    0.25 * s,
                    (r10 - r01) / s );
            }

            double mag = Math.Sqrt( q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w );
            if( mag > double.Epsilon )
            {
                double invMag = 1.0 / mag;
                q.x *= invMag;
                q.y *= invMag;
                q.z *= invMag;
                q.w *= invMag;
            }
            return q;
        }

        public static Matrix4x4Dbl operator +( Matrix4x4Dbl lhs, Matrix4x4Dbl rhs ) => Add( lhs, rhs );
        public static Matrix4x4Dbl operator -( Matrix4x4Dbl lhs, Matrix4x4Dbl rhs ) => Subtract( lhs, rhs );
        public static Matrix4x4Dbl operator -( Matrix4x4Dbl m ) => Multiply( m, -1.0 );
        public static Matrix4x4Dbl operator *( Matrix4x4Dbl lhs, Matrix4x4Dbl rhs ) => Multiply( lhs, rhs );
        public static Matrix4x4Dbl operator *( Matrix4x4Dbl m, double s ) => Multiply( m, s );
        public static Matrix4x4Dbl operator *( double s, Matrix4x4Dbl m ) => Multiply( m, s );

        public static Vector4Dbl operator *( Matrix4x4Dbl lhs, Vector4Dbl vector )
        {
            return new Vector4Dbl(
                lhs.m00 * vector.x + lhs.m01 * vector.y + lhs.m02 * vector.z + lhs.m03 * vector.w,
                lhs.m10 * vector.x + lhs.m11 * vector.y + lhs.m12 * vector.z + lhs.m13 * vector.w,
                lhs.m20 * vector.x + lhs.m21 * vector.y + lhs.m22 * vector.z + lhs.m23 * vector.w,
                lhs.m30 * vector.x + lhs.m31 * vector.y + lhs.m32 * vector.z + lhs.m33 * vector.w );
        }

        public static bool operator ==( Matrix4x4Dbl lhs, Matrix4x4Dbl rhs )
        {
            const double kSqrEpsilon = 1e-20;
            return SqrDistanceCol( lhs.m00 - rhs.m00, lhs.m10 - rhs.m10, lhs.m20 - rhs.m20, lhs.m30 - rhs.m30 ) < kSqrEpsilon
                && SqrDistanceCol( lhs.m01 - rhs.m01, lhs.m11 - rhs.m11, lhs.m21 - rhs.m21, lhs.m31 - rhs.m31 ) < kSqrEpsilon
                && SqrDistanceCol( lhs.m02 - rhs.m02, lhs.m12 - rhs.m12, lhs.m22 - rhs.m22, lhs.m32 - rhs.m32 ) < kSqrEpsilon
                && SqrDistanceCol( lhs.m03 - rhs.m03, lhs.m13 - rhs.m13, lhs.m23 - rhs.m23, lhs.m33 - rhs.m33 ) < kSqrEpsilon;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        private static double SqrDistanceCol( double dx, double dy, double dz, double dw ) =>
            dx * dx + dy * dy + dz * dz + dw * dw;

        public static bool operator !=( Matrix4x4Dbl lhs, Matrix4x4Dbl rhs ) => !(lhs == rhs);

        public override int GetHashCode()
        {
            return GetColumn( 0 ).GetHashCode()
                 ^ (GetColumn( 1 ).GetHashCode() << 2)
                 ^ (GetColumn( 2 ).GetHashCode() >> 2)
                 ^ (GetColumn( 3 ).GetHashCode() >> 1);
        }

        public override bool Equals( object other )
        {
            return other is Matrix4x4Dbl m && Equals( m );
        }

        public bool Equals( Matrix4x4Dbl other )
        {
            return m00.Equals( other.m00 ) && m10.Equals( other.m10 ) && m20.Equals( other.m20 ) && m30.Equals( other.m30 )
                && m01.Equals( other.m01 ) && m11.Equals( other.m11 ) && m21.Equals( other.m21 ) && m31.Equals( other.m31 )
                && m02.Equals( other.m02 ) && m12.Equals( other.m12 ) && m22.Equals( other.m22 ) && m32.Equals( other.m32 )
                && m03.Equals( other.m03 ) && m13.Equals( other.m13 ) && m23.Equals( other.m23 ) && m33.Equals( other.m33 );
        }

        public override string ToString() => ToString( null, null );

        public string ToString( string format ) => ToString( format, null );

        public string ToString( string format, IFormatProvider formatProvider )
        {
            if( string.IsNullOrEmpty( format ) )
                format = "F5";
            if( formatProvider == null )
                formatProvider = CultureInfo.InvariantCulture.NumberFormat;

            return string.Format(
                "{0}\t{1}\t{2}\t{3}\n{4}\t{5}\t{6}\t{7}\n{8}\t{9}\t{10}\t{11}\n{12}\t{13}\t{14}\t{15}\n",
                m00.ToString( format, formatProvider ), m01.ToString( format, formatProvider ), m02.ToString( format, formatProvider ), m03.ToString( format, formatProvider ),
                m10.ToString( format, formatProvider ), m11.ToString( format, formatProvider ), m12.ToString( format, formatProvider ), m13.ToString( format, formatProvider ),
                m20.ToString( format, formatProvider ), m21.ToString( format, formatProvider ), m22.ToString( format, formatProvider ), m23.ToString( format, formatProvider ),
                m30.ToString( format, formatProvider ), m31.ToString( format, formatProvider ), m32.ToString( format, formatProvider ), m33.ToString( format, formatProvider ) );
        }
    }
}