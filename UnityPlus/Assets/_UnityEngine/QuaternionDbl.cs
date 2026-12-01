using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine
{
    /// <summary>
    /// A double-precision <see cref="Quaternion"/>.
    /// </summary>
    [StructLayout( LayoutKind.Sequential )]
    [Serializable]
    public struct QuaternionDbl : IEquatable<Quaternion>, IEquatable<QuaternionDbl>, IFormattable
    {
        const double radToDeg = 180.0 / Math.PI;
        const double degToRad = Math.PI / 180.0;

        /// <summary>
        /// X component of the QuaternionDbl. Don't modify this directly unless you know quaternions inside out.
        /// </summary>
		[SerializeField]
        public double x;

        /// <summary>
        /// Y component of the QuaternionDbl. Don't modify this directly unless you know quaternions inside out.
        /// </summary>
		[SerializeField]
        public double y;

        /// <summary>
        /// Z component of the QuaternionDbl. Don't modify this directly unless you know quaternions inside out.
        /// </summary>
		[SerializeField]
        public double z;

        /// <summary>
        /// W component of the QuaternionDbl. Do not directly modify quaternions.
        /// </summary>
		[SerializeField]
        public double w;

        public double sqrMagnitude { get => (x * x) + (y * y) + (z * z) + (w * w); }

        /// <summary>
        /// Returns the length (norm) of the quaternion.
        /// </summary>
        public double magnitude { get => Math.Sqrt( sqrMagnitude ); }

        public static QuaternionDbl identity { get => new QuaternionDbl( 0.0, 0.0, 0.0, 1.0 ); }

        public double this[int index]
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get
            {
                return index switch
                {
                    0 => x,
                    1 => y,
                    2 => z,
                    3 => w,
                    _ => throw new IndexOutOfRangeException( "Invalid QuaternionDbl index!" ),
                };
            }
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            set
            {
                switch( index )
                {
                    case 0:
                        x = value;
                        break;
                    case 1:
                        y = value;
                        break;
                    case 2:
                        z = value;
                        break;
                    case 3:
                        w = value;
                        break;
                    default:
                        throw new IndexOutOfRangeException( "Invalid QuaternionDbl index!" );
                }
            }
        }

        public QuaternionDbl( double x, double y, double z, double w )
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void Normalize()
        {
            double magn = magnitude;
            if( magn > 1e-15 )
            {
                double invMagn = 1.0 / magn;
                this.x *= invMagn;
                this.y *= invMagn;
                this.z *= invMagn;
                this.w *= invMagn;
            }
            else
            {
                this = identity;
            }
        }

        public QuaternionDbl normalized
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get => Normalize( this );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static QuaternionDbl Normalize( QuaternionDbl value )
        {
            double magn = value.magnitude;
            if( magn > 1e-15 )
            {
                double invMagn = 1.0 / magn;
                return new QuaternionDbl(
                    value.x * invMagn,
                    value.y * invMagn,
                    value.z * invMagn,
                    value.w * invMagn );
            }
            return identity;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Quaternion NormalizeToQuaternion()
        {
            double magn = magnitude;
            if( magn > 1e-15 )
            {
                double invMagn = 1.0 / magn;
                return new Quaternion(
                    (float)(x * invMagn),
                    (float)(y * invMagn),
                    (float)(z * invMagn),
                    (float)(w * invMagn) );
            }
            return Quaternion.identity;
        }

        /// <summary>
        /// The dot product between two rotations.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double Dot( QuaternionDbl a, QuaternionDbl b )
        {
            return (a.x * b.x) + (a.y * b.y) + (a.z * b.z) + (a.w * b.w);
        }

        /// <summary>
        /// Creates a rotation which rotates angle degrees around axis.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static QuaternionDbl AngleAxis( double angle, Vector3Dbl axis )
        {
            double sqrMag = axis.sqrMagnitude;
            if( sqrMag < 1e-30 )
                return identity;

            double halfAngle = angle * degToRad * 0.5;
            Vector3Dbl unitAxis = axis / Math.Sqrt( sqrMag );
            Vector3Dbl axisSin = unitAxis * Math.Sin( halfAngle );

            return new QuaternionDbl( axisSin.x, axisSin.y, axisSin.z, Math.Cos( halfAngle ) );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void ToAngleAxis( out double angle, out Vector3Dbl axis )
        {
            QuaternionDbl q = normalized;
            if( q.w < 0.0 )
            {
                q.x = -q.x;
                q.y = -q.y;
                q.z = -q.z;
                q.w = -q.w;
            }

            double clampedW = Math.Clamp( q.w, -1.0, 1.0 );
            angle = 2.0 * Math.Acos( clampedW ) * radToDeg;

            double den = Math.Sqrt( Math.Max( 0.0, 1.0 - clampedW * clampedW ) );
            if( den < 1e-12 )
            {
                axis = Vector3Dbl.forward;
                return;
            }

            axis = new Vector3Dbl( q.x / den, q.y / den, q.z / den );
        }

        /// <summary>
        /// Returns a rotation that rotates z degrees around the z axis, x degrees around <br/>
        /// the x axis, and y degrees around the y axis; applied in that order.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static QuaternionDbl Euler( Vector3Dbl euler )
        {
            return Euler( euler.x, euler.y, euler.z );
        }

        /// <summary>
        /// Returns a rotation that rotates z degrees around the z axis, x degrees around <br/>
        /// the x axis, and y degrees around the y axis; applied in that order.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static QuaternionDbl Euler( double x, double y, double z )
        {
            x *= degToRad;
            y *= degToRad;
            z *= degToRad;

            double cosX = Math.Cos( x * 0.5 );
            double cosY = Math.Cos( y * 0.5 );
            double cosZ = Math.Cos( z * 0.5 );

            double sinX = Math.Sin( x * 0.5 );
            double sinY = Math.Sin( y * 0.5 );
            double sinZ = Math.Sin( z * 0.5 );

            // The 3 terms on the left are opposite to the corresponding terms on the right (sin <-> cos).
            double qx = (cosX * sinY * sinZ) + (sinX * cosY * cosZ); // The order of the terms depends on the desired rotation order and handedness of the system. Here's order for Unity.
            double qy = (cosX * sinY * cosZ) - (sinX * cosY * sinZ);
            double qz = (cosX * cosY * sinZ) - (sinX * sinY * cosZ);
            double qw = (cosX * cosY * cosZ) + (sinX * sinY * sinZ);

            return new QuaternionDbl( qx, qy, qz, qw ); // possibly needs normalizing??
        }

        public static QuaternionDbl LookRotation( Vector3Dbl forward, Vector3Dbl up )
        {
            double fwdSqrMag = forward.sqrMagnitude;
            if( fwdSqrMag < 1e-30 )
                return identity;

            Vector3Dbl lookAt = forward / Math.Sqrt( fwdSqrMag );

            Vector3Dbl sideRaw = Vector3Dbl.Cross( up, lookAt );
            double sideSqrMag = sideRaw.sqrMagnitude;
            if( sideSqrMag < 1e-30 )
            {
                Vector3Dbl fallbackUp = Math.Abs( lookAt.y ) < 0.9 ? Vector3Dbl.up : Vector3Dbl.forward;
                sideRaw = Vector3Dbl.Cross( fallbackUp, lookAt );
                sideSqrMag = sideRaw.sqrMagnitude;
            }

            Vector3Dbl sideAxis = sideRaw / Math.Sqrt( sideSqrMag );
            Vector3Dbl rotatedUp = Vector3Dbl.Cross( lookAt, sideAxis );

            double trace = sideAxis.x + rotatedUp.y + lookAt.z;
            if( trace > 0.0 )
            {
                double s = 0.5 / Math.Sqrt( trace + 1.0 );
                return new QuaternionDbl(
                    (rotatedUp.z - lookAt.y) * s,
                    (lookAt.x - sideAxis.z) * s,
                    (sideAxis.y - rotatedUp.x) * s,
                    0.25 / s ).normalized;
            }
            else if( sideAxis.x >= rotatedUp.y && sideAxis.x >= lookAt.z )
            {
                double s = 2.0 * Math.Sqrt( Math.Max( 0.0, 1.0 + sideAxis.x - rotatedUp.y - lookAt.z ) );
                return new QuaternionDbl(
                    0.25 * s,
                    (rotatedUp.x + sideAxis.y) / s,
                    (lookAt.x + sideAxis.z) / s,
                    (rotatedUp.z - lookAt.y) / s ).normalized;
            }
            else if( rotatedUp.y >= lookAt.z )
            {
                double s = 2.0 * Math.Sqrt( Math.Max( 0.0, 1.0 + rotatedUp.y - sideAxis.x - lookAt.z ) );
                return new QuaternionDbl(
                    (rotatedUp.x + sideAxis.y) / s,
                    0.25 * s,
                    (lookAt.y + rotatedUp.z) / s,
                    (lookAt.x - sideAxis.z) / s ).normalized;
            }
            else
            {
                double s = 2.0 * Math.Sqrt( Math.Max( 0.0, 1.0 + lookAt.z - sideAxis.x - rotatedUp.y ) );
                return new QuaternionDbl(
                    (lookAt.x + sideAxis.z) / s,
                    (lookAt.y + rotatedUp.z) / s,
                    0.25 * s,
                    (sideAxis.y - rotatedUp.x) / s ).normalized;
            }
        }

        public static QuaternionDbl FromToRotation( Vector3Dbl fromDirection, Vector3Dbl toDirection )
        {
            double fromLenSq = fromDirection.sqrMagnitude;
            double toLenSq = toDirection.sqrMagnitude;
            double k = Math.Sqrt( fromLenSq * toLenSq );
            if( k < 1e-15 )
                return identity;

            double kCosTheta = Vector3Dbl.Dot( fromDirection, toDirection );
            if( kCosTheta <= -k * (1.0 - 1e-12) )
            {
                Vector3Dbl nFrom = fromDirection / Math.Sqrt( fromLenSq );
                Vector3Dbl refAxis = Math.Abs( nFrom.x ) < 0.9 ? Vector3Dbl.right : Vector3Dbl.up;
                Vector3Dbl ortho = Vector3Dbl.Cross( nFrom, refAxis ).normalized;
                return new QuaternionDbl( ortho.x, ortho.y, ortho.z, 0.0 );
            }

            Vector3Dbl cross = Vector3Dbl.Cross( fromDirection, toDirection );
            return new QuaternionDbl( cross.x, cross.y, cross.z, kCosTheta + k ).normalized;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static QuaternionDbl Inverse( QuaternionDbl q )
        {
            double lengthSq = q.sqrMagnitude;
            if( lengthSq != 0.0 )
            {
                double i = 1.0 / lengthSq;
                return new QuaternionDbl( q.x * -i, q.y * -i, q.z * -i, q.w * i );
            }
            return q;
        }

        /// <summary>
        /// Returns the angle in degrees between two rotations.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double Angle( QuaternionDbl a, QuaternionDbl b )
        {
            double dot = Dot( a, b );
            return Math.Acos( Math.Min( Math.Abs( dot ), 1.0 ) ) * 2.0 * radToDeg;
        }

        /// <summary>
        /// Combines the rotations in order: q1, then q2.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static QuaternionDbl Multiply( QuaternionDbl lhs, QuaternionDbl rhs ) // works.
        {
            return new QuaternionDbl(
                (lhs.w * rhs.x) + (lhs.x * rhs.w) + (lhs.y * rhs.z) - (lhs.z * rhs.y),
                (lhs.w * rhs.y) + (lhs.y * rhs.w) + (lhs.z * rhs.x) - (lhs.x * rhs.z),
                (lhs.w * rhs.z) + (lhs.z * rhs.w) + (lhs.x * rhs.y) - (lhs.y * rhs.x),
                (lhs.w * rhs.w) - (lhs.x * rhs.x) - (lhs.y * rhs.y) - (lhs.z * rhs.z) ).normalized;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public override bool Equals( object other )
        {
            if( other is QuaternionDbl q1 )
                return Equals( q1 );
            if( other is Quaternion q2 )
                return Equals( q2 );

            return false;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public bool Equals( Quaternion other )
        {
            return x.Equals( other.x ) && y.Equals( other.y ) && z.Equals( other.z ) && w.Equals( other.w );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public bool Equals( QuaternionDbl other )
        {
            return x.Equals( other.x ) && y.Equals( other.y ) && z.Equals( other.z ) && w.Equals( other.w );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public override int GetHashCode()
        {
            return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2) ^ (w.GetHashCode() >> 1);
        }

        public static QuaternionDbl operator *( QuaternionDbl lhs, QuaternionDbl rhs )
        {
            return Multiply( lhs, rhs );
        }

        public static Vector3Dbl operator *( QuaternionDbl rotation, Vector3Dbl point )
        {
            double x = rotation.x * 2.0;
            double y = rotation.y * 2.0;
            double z = rotation.z * 2.0;
            double xx = rotation.x * x;
            double yy = rotation.y * y;
            double zz = rotation.z * z;
            double xy = rotation.x * y;
            double xz = rotation.x * z;
            double yz = rotation.y * z;
            double wx = rotation.w * x;
            double wy = rotation.w * y;
            double wz = rotation.w * z;

            Vector3Dbl result;
            result.x = (1.0 - (yy + zz)) * point.x + (xy - wz) * point.y + (xz + wy) * point.z;
            result.y = (xy + wz) * point.x + (1.0 - (xx + zz)) * point.y + (yz - wx) * point.z;
            result.z = (xz - wy) * point.x + (yz + wx) * point.y + (1.0 - (xx + yy)) * point.z;
            return result;
        }

        public static explicit operator Quaternion( QuaternionDbl q )
        {
            return new Quaternion( (float)q.x, (float)q.y, (float)q.z, (float)q.w );
        }

        public static implicit operator QuaternionDbl( Quaternion q )
        {
            return new QuaternionDbl( q.x, q.y, q.z, q.w );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        private static bool IsEqualUsingDot( double dot )
        {
            return dot > 0.999999999;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool operator ==( QuaternionDbl lhs, QuaternionDbl rhs )
        {
            return IsEqualUsingDot( Dot( lhs, rhs ) );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool operator !=( QuaternionDbl lhs, QuaternionDbl rhs )
        {
            return !(lhs == rhs);
        }

        public override string ToString()
        {
            return ToString( null, null );
        }

        public string ToString( string format )
        {
            return ToString( format, null );
        }

        public string ToString( string format, IFormatProvider formatProvider )
        {
            if( string.IsNullOrEmpty( format ) )
                format = "F5";

            if( formatProvider == null )
                formatProvider = CultureInfo.InvariantCulture.NumberFormat;

            return String.Format( "({0}, {1}, {2}, {3})", x.ToString( format, formatProvider ), y.ToString( format, formatProvider ), z.ToString( format, formatProvider ), w.ToString( format, formatProvider ) );
        }
    }
}