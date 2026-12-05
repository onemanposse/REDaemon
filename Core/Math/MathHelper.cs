namespace REDaemon.Core.Math
{
    /// <summary>
    ///     Centralized numeric helpers for Forge.Core. built on .NET generic MathHelper.
    /// 
    ///     Provides float-precision constants and generic helpers over INumber&lt;T&gt;-style interfaces,
    ///     with additional overloads for common vector types.
    /// </summary>
    public static class MathHelper
    {
        //==================================================================================================
        //  Constants
        //==================================================================================================
        //  Prime Numbers
        //--------------------------------------------------------------------------------------------------

        public const int BasePrime = 16777213;
        public const byte MaxPrime8 = 251;
        public const ushort MaxPrime16 = 65521;
        public const uint MaxPrime32 = 4294967291;
        public const ulong MaxPrime64 = 18446744073709551557;

        //--------------------------------------------------------------------------------------------------
        //  Variations of Pi
        //--------------------------------------------------------------------------------------------------

        public const float PiF = (float)System.Math.PI;
        public const double Pi = System.Math.PI;
        public const float TwoPiF = (float)System.Math.Tau;
        public const double TwoPi = System.Math.Tau;
        public const float HalfPiF = (float)System.Math.PI * 0.5f;
        public const double HalfPi = System.Math.PI * 0.5;
        public const float QuarterPiF = (float)System.Math.PI * 0.25f;
        public const double QuarterPi = System.Math.PI * 0.25;
        public const float OneThirdPiF = (float)System.Math.PI / 3.0f;
        public const double OneThirdPi = System.Math.PI / 3.0;

        //--------------------------------------------------------------------------------------------------
        //  Other Constants
        //--------------------------------------------------------------------------------------------------

        public const float EulersNumberF = (float)System.Math.E;
        public const double EulersNumber = System.Math.E;

        public const float Deg2Rad = MathHelper.PiF / 180.0f;
        public const float Rad2Deg = 180.0f / MathHelper.PiF;

        public const float Epsilon = 1e-8f;
        public const double EpsilonD = 1e-8;


        //==================================================================================================
        //  Static Members
        //==================================================================================================

        /// <summary>
        ///     Gets the positive infinity value for the specified numeric type.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T PositiveInfinity<T>() where T : IFloatingPointIeee754<T>
            => T.PositiveInfinity;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets the negative infinity value for the specified numeric type.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T NegativeInfinity<T>() where T : IFloatingPointIeee754<T>
            => T.NegativeInfinity;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets the NaN value for the specified numeric type.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T NaN<T>() where T : IFloatingPointIeee754<T>
            => T.NaN;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the maximum value for the specified numeric type.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T MaxValue<T>() where T : IMinMaxValue<T>
            => T.MaxValue;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the minimum value for the specified numeric type.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T MinValue<T>() where T : IMinMaxValue<T>
            => T.MinValue;


        //==================================================================================================
        //  Static Methods
        //==================================================================================================

        /// <summary>
        ///     Returns the absolute value of the specified number.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Abs<T>(T x) where T : ISignedNumber<T>
            => T.Abs(x);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the smallest integer greater than or equal to the specified value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Ceiling<T>(T value) where T : IFloatingPoint<T>
            => T.Ceiling(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Constrains a value so it remains within the inclusive range defined by
        ///     <paramref name="min"/> and <paramref name="max"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Clamp<T>(T value, T min, T max) where T : INumber<T>
            => (value < min) ? min : (value > max) ? max : value;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Constrains a value so it remains within the inclusive range [0, 1].
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Clamp01<T>(T value) where T : INumber<T>
            => Clamp(value, T.Zero, T.One);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Computes the integer element of the specified value.
        /// </summary>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Floor<T>(T value) where T : IFloatingPoint<T>
            => T.Floor(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Computes the natural logarithm of the specified value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Log<T>(T value) where T : ILogarithmicFunctions<T>
            => T.Log(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the larger of the two specified values.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Max<T>(T x, T y) where T : INumber<T>
            => x > y ? x : y;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the largest of the three specified values.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Max<T>(T x, T y, T z) where T : INumber<T>
            //=> Max(x, Max(y, z));
            => x > y && x > z
                ? x
                : y > z
                    ? y
                    : z;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the smaller of the two specified values.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Min<T>(T x, T y) where T : INumber<T>
            => x < y ? x : y;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the smallest of the three specified values.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Min<T>(T x, T y, T z) where T : INumber<T>
            //=> Min(x, Min(y, z));
            => x < y && x < z
                ? x
                : y < z
                    ? y
                    : z;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Rounds a value to the nearest integer using the specified rounding mode
        /// (default:  MidpointRounding.ToEven).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Round<T>(T value, MidpointRounding mode = MidpointRounding.ToEven) where T : IFloatingPoint<T>
            => T.Round(value, mode);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns -1 if the value is negative, 0 if it is zero, or 1 if it is positive.
        /// </summary>
        /// <exception cref="ArithmeticException">Thrown if the value is NaN.</exception>
        public static int Sign<T>(T value) where T : ISignedNumber<T>
        {
            if (T.IsNaN(value))
                throw new ArithmeticException(nameof(value));
            if (T.IsZero(value))
                return 0;
            if (T.IsNegative(value))
                return -1;

            return 1;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Determines whether the specified value is NaN.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNaN<T>(T value) where T : IFloatingPointIeee754<T>
            => T.IsNaN(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Determines whether the specified value is positive or negative infinity.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsInfinity<T>(T value) where T : IFloatingPointIeee754<T>
            => T.IsInfinity(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Determines whether the specified value is finite.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsFinite<T>(T value) where T : IFloatingPointIeee754<T>
            => T.IsFinite(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Determines whether the specified value is positive infinity.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsPositiveInfinity<T>(T value) where T : IFloatingPointIeee754<T>
            => T.IsPositiveInfinity(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Determines whether the specified value is negative infinity.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNegativeInfinity<T>(T value) where T : IFloatingPointIeee754<T>
            => T.IsNegativeInfinity(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the square root of the specified value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Sqrt<T>(T value) where T : IRootFunctions<T>
            => T.Sqrt(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the cube root of the specified value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Cbrt<T>(T value) where T : IRootFunctions<T>
            => T.Cbrt(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Raises a numeric value to a specified power.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Pow<T>(T value, T power) where T : IPowerFunctions<T>
            => T.Pow(value, power);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns e raised to the specified power.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Exp<T>(T value) where T : IExponentialFunctions<T>
            => T.Exp(value);

        //--------------------------------------------------------------------------------------------------
        //  Trigonometric Functions
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Returns the sine of the specified angle (in radians).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Sin<T>(T value) where T : ITrigonometricFunctions<T>
           => T.Sin(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the cosine of the specified angle (in radians).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Cos<T>(T value) where T : ITrigonometricFunctions<T>
            => T.Cos(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns a Tuple containing both the sine and cosine of the value (in radians), in that order.
        /// </summary>
        public static (T, T) SinCos<T>(T value) where T : ITrigonometricFunctions<T>
            => T.SinCos(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns a Tuple containing both the sin and cosine of a value multiplied by PiF, in the order.
        /// </summary>
        public static (T, T) SinCosPi<T>(T value) where T : ITrigonometricFunctions<T>
            => T.SinCosPi(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the tangent of the specified angle (in radians).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Tan<T>(T value) where T : ITrigonometricFunctions<T>
            => T.Tan(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the angle whose sine is the specified value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Asin<T>(T value) where T : ITrigonometricFunctions<T>
            => T.Asin(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the angle whose cosine is the specified value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Acos<T>(T value) where T : ITrigonometricFunctions<T>
            => T.Acos(value);

        /// <summary>
        ///     Returns the angle whose tangent is the specified value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Atan<T>(T value) where T : ITrigonometricFunctions<T>
            => T.Atan(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the inverse hyperbolic sine of the specified value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Asinh<T>(T value) where T : IHyperbolicFunctions<T>
            => T.Asinh(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the inverse hyperbolic cosine of the specified value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Acosh<T>(T value) where T : IHyperbolicFunctions<T>
            => T.Acosh(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the inverse hyperbolic tangent of the specified value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Atanh<T>(T value) where T : IHyperbolicFunctions<T>
            => T.Atanh(value);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the angle whose tangent is <paramref name="y"/> divided by <paramref name="x"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Atan2<T>(T y, T x) where T : IFloatingPointIeee754<T>
            => T.Atan2(y, x);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns the angle whose tangent is <paramref name="y"/>/<paramref name="x"/>,
        ///     normalized to the range [0, 2π).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Atan3<T>(T y, T x) where T : IFloatingPointIeee754<T>
        {
            T result = T.Atan2(y, x);

            if (result < T.Zero)
                result += T.Tau;

            return result;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Wraps an angle so it falls within the range [-π, π).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T NormalizeAngle<T>(T angle) where T : IFloatingPointIeee754<T>
        {
            angle = angle % T.Tau;

            if (angle < -T.Pi)
                angle += T.Tau;
            else if (angle >= T.Pi)
            {
                angle -= T.Tau;
            }

            return angle;
        }
    }
}
