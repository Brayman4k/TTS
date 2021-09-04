using System;

public class AutenticacaoGoogle
{
	public AutenticacaoGoogle()
	{
	}

    public object AuthImplicit(string projectId)
    {
        // If you don't specify credentials when constructing the client, the
        // client library will look for credentials in the environment.
        var credential = GoogleCredential.GetApplicationDefault();
        var storage = StorageClient.Create(credential);
        // Make an authenticated API request.
        var buckets = storage.ListBuckets(projectId);
        foreach (var bucket in buckets)
        {
            Console.WriteLine(bucket.Name);
        }
        return null;
    }

    private static void PegarCredenciaisGoogle()
    {
        var value = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS");

        if (value == null)
        {
            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", @"C:\Users\braya\Downloads\tts-325012-575e761556a5.json");
            // Now retrieve it.
            value = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS");
        }
    }
}
