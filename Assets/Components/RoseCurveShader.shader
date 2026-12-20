Shader "Unlit/RoseCurveShader"
{
    Properties
    {
        [HideInInspector] _MainTex ("(Unused)", 2D) = "black" {}
        _timeOrigin ("Time Origin", float) = 0.
        _lightPower ("Light Power", float) = .002
        [MainColor] _lowColor ("Low-intense Color", Color) = (0., 0., 1., 1.)
        _midColor ("Medium-intense Color", Color) = (0., 1., 0., 1.)
        _hiColor ("High-intense Color", Color) = (1., 0., 0., 1.)
        _roseNumerator ("Rose Numerator", integer) = 11
        _roseDenominator ("Rose Denominator", integer) = 10
        _roseRadius ("Rose Radius", float) = 0.8
    }

    // It has only one sub shader
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            float _timeOrigin;
            float _lightPower;
            float4 _lowColor;
            float4 _midColor;
            float4 _hiColor;
            uint _roseNumerator;
            uint _roseDenominator;
            float _roseRadius;

            // data from the vertex shader
            struct Varyings
            {
                float2 p : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            Varyings vert (appdata_img v)
            {
                const float t = _Time.y - _timeOrigin;
                const float inverseScale = max(_ScreenParams.x, _ScreenParams.y) / min(_ScreenParams.x, _ScreenParams.y);
                const float rotation = t / 60. * (2. - 60 * _roseDenominator % (2 * _roseNumerator) / (float)_roseNumerator) * UNITY_PI;
                const float rotationCos = cos(rotation);
                const float rotationSin = sin(rotation);
                Varyings o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                // Fit to shorter bound
                o.p = (v.texcoord * 2. - 1.) * inverseScale / _roseRadius;
                // Swap x/y and spin
                o.p = float2(
                    o.p.x * rotationSin + o.p.y * rotationCos,
                    o.p.x * rotationCos - o.p.y * rotationSin
                );
                return o;
            }

            // main process to make the art
            float4 frag (float2 p : TEXCOORD0) : SV_Target
            {
                const float t = _Time.y - _timeOrigin;
                const float brightness = clamp(min(t, 60. - t), 0., 1.) * _lightPower;
                // Use the plain value in stead of squared to use with the signed radius
                float radius = length(p);
                float angle = atan2(p.y, p.x);
                int isAngleSigned = angle < 0.0 ? 1 : 0;
                if (isAngleSigned) {
                    angle += UNITY_PI;
                }
                // Decide the intensity
                float intensity = 0.0;
                // Rose curve
                int maxStep = 2 * _roseDenominator;
                float d = 1.0 / (float)maxStep;
                for (int i = maxStep; i--;) {
                    float r = sin((UNITY_PI * i + angle) * _roseNumerator / _roseDenominator);
                    if (i & 1 ^ isAngleSigned) {
                        r = -r;
                    }
                    intensity += brightness / abs(radius - r) * d;
                }
                // Light point on the rose curve
                float theta = t * UNITY_PI / _roseNumerator * _roseDenominator;
                float r = sin(t * UNITY_PI);
                float2 pointPos = float2(r * cos(theta), r * sin(theta));
                intensity += _lightPower / distance(p, pointPos);

                // Set the color by the intensity
                return
                    _lowColor * smoothstep(0., 1., intensity) +
                    _midColor * smoothstep(1., 2., intensity) +
                    _hiColor * smoothstep(2., 3., intensity);
            }
            ENDHLSL
        }
    }
}
    