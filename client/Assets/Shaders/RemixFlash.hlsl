#ifndef AC_REMIX_FLASH_INCLUDED
#define AC_REMIX_FLASH_INCLUDED
// One predominantly diffuse pulse from the local bore. The same world point
// drives moving weapon parts, hands, surfaces and targets within arm's reach.
float4 _RemixFlash;
half3 FlashLighting(float3 world, half3 normal, half3 color, half metal)
{
    half3 bounce=half3(0,0,0);
    UNITY_BRANCH if (_RemixFlash.w > .001)
    {
        float3 delta=_RemixFlash.xyz-world;
        float d2=dot(delta,delta);
        half falloff=saturate(1-d2*.35)/(1+6.5*d2);
        half facing=saturate(dot(delta*rsqrt(.001+d2),normal));
        half gain=_RemixFlash.w*falloff*(.26+.74*facing);
        bounce=half3(1,.53,.184)*gain*(.195+.38*metal+color*.34);
    }
    return bounce;
}
#endif
