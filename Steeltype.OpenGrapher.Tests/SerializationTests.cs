using Newtonsoft.Json;
using NUnit.Framework;
using Steeltype.OpenGrapher.KnownSchemas;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Steeltype.OpenGrapher.Tests
{
    [TestFixture]
    public class SerializationTests
    {
        [Test]
        public async Task ShouldExportOpenGraphAsDictionaryAsync()
        {
            var site = await OpenGrapher.LoadAsync(TestData.VALID_HTML_BASIC_SCHEMA);

            var openGraphDictionary = site.OpenGraphToDictionary();

            var serializedSchema = JsonConvert.SerializeObject(openGraphDictionary);

            var deserializedSchema = JsonConvert.DeserializeObject<Dictionary<string, string[]>>(serializedSchema);

            Assert.That(deserializedSchema, Is.EqualTo(openGraphDictionary));
        }

        [Test]
        public async Task ShouldExportMetaTagsAsDictionaryAsync()
        {
            var site = await OpenGrapher.LoadAsync(TestData.VALID_HTML_BASIC_SCHEMA);

            var metaTagsDictionary = site.MetaTagsToDictionary();

            var serializedSchema = JsonConvert.SerializeObject(metaTagsDictionary);

            var deserializedSchema = JsonConvert.DeserializeObject<Dictionary<string, string[]>>(serializedSchema);

            Assert.That(deserializedSchema, Is.EqualTo(metaTagsDictionary));
        }

        [Test]
        public async Task CanSerializeBasicOpenGraphSchemaAsync()
        {
            var site = await OpenGrapher.LoadAsync(TestData.VALID_HTML_BASIC_SCHEMA);

            var schema = site.Extract<BasicSchema>();

            var serializedSchema = JsonConvert.SerializeObject(schema);

            var deserializedSchema = JsonConvert.DeserializeObject<BasicSchema>(serializedSchema);

            Assert.That(deserializedSchema, Is.EqualTo(schema));
        }

        [Test]
        public async Task ShouldHtmlEncodeOpenGraphOutputAsync()
        {
            const string html = "<html><head><meta property=\"og:a&lt;b&gt;&quot;c\" content=\"&lt;b&gt;x&lt;/b&gt; &quot;y&quot; &amp;amp; z\" /></head></html>";
            var site = await OpenGrapher.LoadAsync(html);

            var output = site.OpenGraphToHTML();

            Assert.That(output.Trim(), Is.EqualTo("<meta property=\"og:a&lt;b&gt;&quot;c\" content=\"&lt;b&gt;x&lt;/b&gt; &quot;y&quot; &amp;amp; z\" />"));
        }

        [Test]
        public async Task ShouldHtmlEncodeMetaTagsOutputAsync()
        {
            const string html = "<html><head><meta name=\"a&lt;b&gt;&quot;c\" content=\"&lt;b&gt;x&lt;/b&gt; &quot;y&quot; &amp;amp; z\" /></head></html>";
            var site = await OpenGrapher.LoadAsync(html);

            var output = site.MetaTagsToHTML();

            Assert.That(output, Does.Contain("property=\"a&lt;b&gt;&quot;c\" content=\"&lt;b&gt;x&lt;/b&gt; &quot;y&quot; &amp;amp; z\""));
        }
    }
}