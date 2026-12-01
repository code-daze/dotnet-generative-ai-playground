namespace SK_CSharp_Embeddings_App.Embeddings;

internal static class CosineSimilarity
{
    public static double Calculate(
        ReadOnlySpan<float> left,
        ReadOnlySpan<float> right)
    {
        if (left.Length == 0 || right.Length == 0)
        {
            throw new ArgumentException("Vectors cannot be empty.");
        }

        if (left.Length != right.Length)
        {
            throw new ArgumentException(
                "Vectors must have the same number of dimensions.");
        }

        double dot = 0;
        double leftMagnitudeSquared = 0;
        double rightMagnitudeSquared = 0;

        for (var i = 0; i < left.Length; i++)
        {
            dot += (double)left[i] * right[i];
            leftMagnitudeSquared += (double)left[i] * left[i];
            rightMagnitudeSquared += (double)right[i] * right[i];
        }

        if (leftMagnitudeSquared == 0 || rightMagnitudeSquared == 0)
        {
            throw new ArgumentException(
                "Cosine similarity is undefined for a zero vector.");
        }

        return dot /
            (Math.Sqrt(leftMagnitudeSquared) *
             Math.Sqrt(rightMagnitudeSquared));
    }
}
