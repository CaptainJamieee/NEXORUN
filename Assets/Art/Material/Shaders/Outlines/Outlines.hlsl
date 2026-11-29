struct ScharrOperators {
    float3x3 x;
    float3x3 y;
};

ScharrOperators GetEdgeDetectionKernels() {
    ScharrOperators kernels;
    kernels.x = float3x3(-3, -10, -3, 0, 0, 0, 3, 10, 3);
    kernels.y = float3x3(-3, 0, 3, -10, 0, 10, -3, 0, 3);
    return kernels;
}

void DepthBasedOutlines_float(float2 screenUV, float2 px, float mask, out float outlines) {
    outlines = 0;
#ifdef UNITY_DECLARE_DEPTH_TEXTURE_INCLUDED
    float maskWeight = saturate(mask);
    ScharrOperators kernels = GetEdgeDetectionKernels();
    float gx = 0;
    float gy = 0;
    
    for (int i = -1; i <= 1; i++) {
        for (int j = -1; j <= 1; j++) {
            if (i == 0 && j == 0) continue;
            float2 offset = float2(i, j) * px;
            float depth = SampleSceneDepth(screenUV + offset);
            gx += depth * kernels.x[i + 1][j + 1]; // bcuz matrices start with 0 and not -1
            gy += depth * kernels.y[i + 1][ j + 1];
        }
    }

    float g = sqrt(gx * gx + gy * gy);
    outlines = step(.02, g) * maskWeight;
#endif
}

void NormalBasedOutlines_float(float2 screenUV, float2 px, float mask, out float outlines) {
    outlines = 0;
#ifdef UNITY_DECLARE_NORMALS_TEXTURE_INCLUDED
    float maskWeight = saturate(mask);
    ScharrOperators kernels = GetEdgeDetectionKernels();
    float gx = 0;
    float gy = 0;
    float3 currentNormal = SampleSceneNormals(screenUV);

    for (int i = -1; i <= 1; i++) {
        for (int j = -1; j <= 1; j++) {
            if (i == 0 && j == 0) continue;
            float2 offset = float2(i, j) * px;
            float3 normal = SampleSceneNormals(screenUV + offset);
            float dp = dot(currentNormal, normal);

            gx += dp * kernels.x[i + 1][j + 1];
            gy += dp * kernels.y[i + 1][j + 1];
        }
    }
    float g = sqrt(gx * gx + gy * gy);
    outlines = step(2, g) * maskWeight;
#endif
}