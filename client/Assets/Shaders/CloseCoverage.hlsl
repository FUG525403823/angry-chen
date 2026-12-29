#ifndef AC_CLOSE_COVERAGE_INCLUDED
#define AC_CLOSE_COVERAGE_INCLUDED
// The whole actor shares one screen-space mask. Overlapping clothes, weapon
// parts and depth passes never fill the holes left by a nearer surface.
void CloseCoverage(float2 pixel, half coverage)
{
    if (coverage < 1)
    {
        float2 p = floor(pixel);
        float threshold = frac(52.982 * frac(dot(p, float2(.06711056, .00583715))));
        clip(coverage - threshold);
    }
}
#endif
