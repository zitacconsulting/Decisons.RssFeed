using DecisionsFramework.Design.ConfigurationStorage.Attributes;
using DecisionsFramework.Design.Flow;
using DecisionsFramework.Design.Flow.CoreSteps;
using DecisionsFramework.Design.Flow.Mapping;
using DecisionsFramework.Design.Properties;

namespace Decisions.RssFeed.Steps;

[AutoRegisterStep("Get RSS Feed Info", "Integration", "RSS")]
[Writable]
public class GetRssFeedInfo : BaseFlowAwareStep, ISyncStep, IDataConsumer, IDataProducer
{
    [WritableValue]
    private int timeoutSeconds = 30;

    [WritableValue]
    private bool ignoreSslErrors;

    [PropertyClassification(0, "Timeout (seconds)", new string[] { "Settings" })]
    public int TimeoutSeconds
    {
        get { return timeoutSeconds; }
        set { timeoutSeconds = value; }
    }

    [PropertyClassification(1, "Ignore SSL Errors", new string[] { "Settings" })]
    public bool IgnoreSslErrors
    {
        get { return ignoreSslErrors; }
        set { ignoreSslErrors = value; }
    }

    public DataDescription[] InputData
    {
        get
        {
            return new DataDescription[]
            {
                new DataDescription((DecisionsType)new DecisionsNativeType(typeof(string)), "Feed URL"),
            };
        }
    }

    public override OutcomeScenarioData[] OutcomeScenarios
    {
        get
        {
            return new OutcomeScenarioData[]
            {
                new OutcomeScenarioData("Done", new DataDescription(typeof(RssFeedInfo), "Feed Info", false)),
                new OutcomeScenarioData("Error", new DataDescription(typeof(string), "Error Message")),
            };
        }
    }

    public ResultData Run(StepStartData data)
    {
        string? feedUrl = data.Data["Feed URL"] as string;

        try
        {
            var feed = FeedHelper.Read(feedUrl!, timeoutSeconds, ignoreSslErrors);

            return new ResultData("Done", new Dictionary<string, object>
            {
                { "Feed Info", new RssFeedInfo(feed) }
            });
        }
        catch (Exception e)
        {
            return new ResultData("Error", new Dictionary<string, object>
            {
                { "Error Message", e.ToString() }
            });
        }
    }
}
