Shader "Hidden/Rua/Cash"
{
    Properties
    {
        _Aspect ("Aspect", Float) = 1.777778
        _Phase ("Time in seconds", Float) = 0
    }
    SubShader
    {
        Pass
        {
            ZTest Always ZWrite Off Cull Off
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Aspect, _Phase;
            static const float2 Size = float2(.98, .45);

            float fleck(float2 p)
            {
                float3 q = frac(p.xyx * float3(.1031, .11369, .13787));
                q += dot(q, q.yzx + 19.19);
                return frac((q.x + q.y) * q.z) - .5;
            }

            float2 localXZ(float2 v, float2 cs)
            {
                return float2(v.x * cs.x - v.y * cs.y, dot(v, cs.yx));
            }

            float boxDistance(float2 p, float2 radius)
            {
                float2 d = abs(p) - radius;
                return length(max(d, 0)) + min(0, max(d.x, d.y));
            }

            struct Hit
            {
                float t;
                float3 localPos;
                float3 normal;
                float3 extent;
                float2 angle;
                float group;
            };

            // Analytic intersections. Each complete pile is one volume, except for
            // the two misaligned bundles resting on the foreground stacks.
            void pile(float3 eye, float3 ray, float2 center, float2 cs, float baseY,
                      float topY, float group, inout Hit hit)
            {
                float2 o = localXZ(eye.xz - center, cs);
                float2 d = localXZ(ray.xz, cs);
                float3 origin = float3(o.x, eye.y - (baseY + topY) * .5, o.y);
                float3 dir = float3(d.x, ray.y, d.y);
                float3 ext = float3(Size.x, (topY - baseY) * .5, Size.y);
                float3 inv = rcp(dir + 1e-7);
                float3 mid = -origin * inv, span = abs(inv) * ext;
                float3 a = mid - span, b = mid + span;
                float t = max(a.x, max(a.y, a.z));
                if (t < hit.t && t < min(b.x, min(b.y, b.z)))
                {
                    hit.t = t;
                    hit.localPos = origin + dir * t;
                    hit.normal = -sign(dir) * step(a.yzx, a.xyz) * step(a.zxy, a.xyz);
                    hit.extent = ext;
                    hit.angle = cs;
                    hit.group = group;
                }
            }

            // The key light sits above and behind the left edge of the frame.
            float shade(float3 world, float2 center, float2 cs, float height)
            {
                float h = max(0, height - world.y);
                float2 v = world.xz - center;
                float d = max(0, boxDistance(localXZ(v, cs), Size));
                float cast = boxDistance(localXZ(v - h * float2(.26, .39), cs), Size);
                float contact = .50 * exp2(-10 * d) + .20 * exp2(-2.9 * d);
                float penumbra = 1 - smoothstep(-.10, .12 + .21 * h, cast);
                return 1 - max(contact, .45 * penumbra) * saturate(h * 6);
            }

            float3 backdrop(float2 p, float2 uv)
            {
                float3 ink = lerp(float3(.036,.052,.058), float3(.10,.175,.156), uv.y);
                ink += float3(.12,.16,.127) * exp2(-3.2 * dot(p, p));
                float2 r = (p + float2(.18, -.06)) * float2(.84, 1);
                float a = atan2(r.y, r.x), d = length(r);
                float petals = cos(14 * a + 2 * d) * .063 + cos(7 * a - 4 * d) * .047;
                float2 waves = (d + float2(petals, -petals)) * 134;
                float2 weave = smoothstep(.78, .995, cos(waves));
                float pattern = (weave.x + weave.y) * smoothstep(.16,.7,d);
                ink -= float3(.014,.022,.017) * pattern;
                ink += .006 * fleck(floor(uv * float2(1730, 970)));
                return ink;
            }

            // Printed face of the imaginary currency. Interlaced engraving, a
            // compass rose, an arch and small registration marks. No text or atlas.
            float3 printFace(float2 p)
            {
                float2 q = p / Size;
                float border = max(abs(q.x), abs(q.y) * .97);
                float3 paper = float3(.725,.807,.642);
                float3 green = float3(.24,.415,.327);
                float3 dark = float3(.15,.28,.245);
                float edge = boxDistance(p, Size - .05);
                float lines = cos(112 * p.y + 4 * sin(12 * p.x)) *
                              cos(75 * p.x - 3 * sin(19 * p.y));
                float3 c = lerp(paper, green, .26 + .085 * lines);
                c = lerp(c, green, .92 * (1 - smoothstep(.002, .009, abs(edge + .022))));
                c = lerp(c, paper, smoothstep(-.004,.002,edge));
                c = lerp(c, green, .68 * (1 - smoothstep(.004,.011,abs(edge))));

                float2 u = p - float2(-.504, 0);
                float r = length(u), a = atan2(u.y, u.x);
                float wave = r + .021 * cos(18 * a);
                float ring = 1 - smoothstep(.004, .012, abs(wave - .283));
                c = lerp(c, green, saturate(ring + .55 * (1 - smoothstep(.292,.32,r))));
                c += .063 * cos(156 * wave) * smoothstep(.13,.24,r) * (1 - smoothstep(.26,.32,r));
                c = lerp(c, dark, 1 - smoothstep(.191,.199,r));
                float star = .089 + .074 * pow(abs(cos(4 * a)), 7);
                c = lerp(c, paper, 1 - smoothstep(star,star+.009,r));
                c = lerp(c, green, 1 - smoothstep(.036,.045,r));

                float2 v = p - float2(.565, -.022);
                v.y = -v.y;
                float arch = length(float2(v.x, max(0, v.y)));
                float pillars = 1 - smoothstep(.003,.011,abs(arch - .17));
                pillars += 1 - smoothstep(.003,.011,abs(arch - .21));
                pillars += (1 - smoothstep(.004,.011,abs(v.y + .165))) * step(abs(v.x), .25);
                c = lerp(c, green, saturate(pillars) * smoothstep(-.18,-.16,v.y));
                float blocks = step(.4, frac(19 * p.x)) * step(.254, abs(p.y)) * step(abs(p.y),.284);
                c = lerp(c, dark, blocks * step(abs(p.x - .574),.223) * .69);
                c += .045 * smoothstep(.92,.998,border);
                return c;
            }

            float3 money(Hit hit, float3 world, float visibility)
            {
                float3 p = hit.localPos, n = hit.normal;
                float2 axis = hit.angle;
                bool top = n.y > .5;
                float along = abs(n.z) > .5 ? p.x : p.z;
                float2 paperUV = top ? p.xz : float2(along, p.y);
                float grains = fleck(floor(paperUV * 295));
                float coarse = fleck(floor(paperUV * float2(57,189)));
                float depth = hit.extent.y - p.y;
                float pack = depth / .24;
                float seam = abs(frac(pack + .5) - .5);
                float3 c;
                if (top)
                {
                    c = printFace(p.xz);
                }
                else
                {
                    // Alternating fibres and fine ink along the trimmed edges.
                    float sheet = depth * 76;
                    float rough = fleck(float2(floor(sheet), hit.group));
                    float loose = fleck(float2(floor(sheet), floor(along * 6)));
                    float layer = .052 * rough + .026 * loose + .014 * cos(6.283185 * sheet);
                    c = float3(.553,.656,.507) + layer;
                    c += .050 * fleck(float2(floor(pack), hit.group));
                    c *= .75 + .25 * smoothstep(0,.064,seam);
                    c += .062 * (1 - smoothstep(.017,.046, abs(frac(pack) - .052)));
                    float corner = abs(n.z) > .5 ? hit.extent.x : hit.extent.z;
                    c *= .91 + .09 * smoothstep(.03,.19,corner - abs(along));
                }

                // A folded dusty-blue paper strap. Darkened tucked edges and a
                // fine double rule pick up the same key light as the notes.
                float band = abs(p.x + .012 * hit.group + .018 * p.z);
                float3 blue = float3(.565,.747,.826);
                blue -= float3(.21,.204,.16) * (1 - smoothstep(.003,.009,abs(band - .132)));
                blue += .11 * (1 - smoothstep(.002,.007,abs(band - .114)));
                blue += .017 * cos(209 * p.x);
                if (!top) blue *= .835 + .165 * smoothstep(.0,.102,seam);
                c *= .82 + .18 * smoothstep(.159,.18,band);
                c = lerp(c,blue, 1 - smoothstep(.156,.162,band));
                c += .041 * grains + .026 * coarse;

                float2 worldN = float2(dot(n.xz, float2(axis.x, axis.y)),
                                      dot(n.xz, float2(-axis.y, axis.x)));
                float sun = dot(worldN, float2(-.83,-.56));
                float3 light = top ? float3(1.075,1.059,.98) :
                    float3(.609,.663,.695) + sun * float3(.195,.152,.114);
                if (!top) light *= .66 + .34 * smoothstep(-.05,.49,world.y);
                float3 edges = hit.extent - abs(p) + abs(n);
                float bevel = min(edges.x,min(edges.y,edges.z));
                float rim = 1 - smoothstep(0,.012,bevel);
                c = (c * light + rim * float3(.097,.111,.093)) * visibility;
                return c;
            }

            float4 frag(v2f_img input) : SV_Target
            {
                float2 uv = input.uv;
                float aspect = max(1, _Aspect);
                float2 p = (uv - float2(.714,.502)) * float2(aspect, 1);
                p *= max(1, 1.62 / aspect);
                float3 forward = float3(0, -.477, -.878903);
                float3 up = float3(0, -forward.z, forward.y);
                float3 eye = float3(.026 * sin(_Phase * .19), .71, 0) - 7.35 * forward;
                float3 ray = 1.76 * forward + up * p.y + float3(p.x,0,0);
                Hit hit = (Hit)0;
                hit.t = -eye.y / ray.y;
                const float2 A = float2(-1,-.95), B = float2(1.23,-1.07);
                const float2 C = float2(.37,.57), D = float2(-1.30,.65);
                const float2 capC = float2(.31,.535), capD = float2(-1.27,.63);
                const float2 turnC = float2(.978031,.20846), turnD = float2(.267499,-.963558);
                const float2 ta = float2(.961055,-.276356), tb = float2(.867819,.496880);
                const float2 tc = float2(.946042,.324043), td = float2(.39934,-.916803);
                pile(eye,ray,A,ta,0,1.68,1,hit);
                pile(eye,ray,B,tb,0,1.44,2,hit);
                pile(eye,ray,C,tc,0,.96,3,hit);
                pile(eye,ray,capC,turnC,.96,1.20,3,hit);
                pile(eye,ray,D,td,0,.48,4,hit);
                pile(eye,ray,capD,turnD,.48,.72,4,hit);

                float3 world = eye + ray * hit.t;
                float vis = 1;
                if (hit.group != 1) vis *= shade(world,A,ta,1.68);
                if (hit.group != 2) vis *= shade(world,B,tb,1.44);
                if (hit.group != 3) vis *= shade(world,C,tc,1.20);
                if (hit.group != 4) vis *= shade(world,D,td,.72);
                if (hit.group >= 3 && hit.extent.y > .15)
                {
                    bool nearRight = hit.group == 3;
                    float seamY = nearRight ? .96 : .48;
                    float overhang = shade(world, nearRight ? capC : capD, nearRight ? turnC : turnD, seamY + .24);
                    vis *= lerp(1, overhang, smoothstep(seamY - .091, seamY, world.y));
                }
                float3 color;
                if (hit.group > 0) color = money(hit,world, .28 + .72 * vis);
                else color = backdrop(p,uv) * (.24 + .76 * vis);
                float mask = smoothstep(.035,.58,uv.x);
                color *= .53 + .47 * mask;
                color *= 1 - .23 * dot(uv-.5,uv-.5);
                // Restrained sage paper, blue-grey straps and a charcoal backdrop.
                float gray = dot(color, float3(.2126,.7152,.0722));
                float chroma = hit.group > 0 ? .195 : .085;
                color = saturate(lerp(gray.xxx, color, chroma));
                return float4(GammaToLinearSpaceExact(color.r), GammaToLinearSpaceExact(color.g),
                              GammaToLinearSpaceExact(color.b), 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
