[System.Serializable]
public class TrainingExample
{
     public int schemaVersion = CinematicFeatures.SchemaVersion;
     public string shotName;
     public int shotId;
     public float[] input;
     public float[] target;
     public string timestampUtc;
}
