using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qack2.Constants
{
    // Represents a single element: <add value="..." />
    public class CmsFileElement : ConfigurationElement
    {
        [ConfigurationProperty("value", IsRequired = true, IsKey = true)]
        public string Value
        {
            get { return (string)this["value"]; }
            set { this["value"] = value; }
        }
    }

    // Represents the collection of CmsFileElement
    public class CmsFileCollection : ConfigurationElementCollection
    {
        protected override ConfigurationElement CreateNewElement()
        {
            return new CmsFileElement();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((CmsFileElement)element).Value;
        }

        // This allows you to use: collection[index]
        public CmsFileElement this[int index]
        {
            get { return (CmsFileElement)BaseGet(index); }
        }

        // This allows you to use: collection["value"]
        public new CmsFileElement this[string key]
        {
            get { return (CmsFileElement)BaseGet(key); }
        }
    }

    // Represents the entire <CmsFilesSection>
    public class CmsFilesSection : ConfigurationSection
    {
        [ConfigurationProperty("", IsDefaultCollection = true)]
        [ConfigurationCollection(typeof(CmsFileCollection), AddItemName = "add")]
        public CmsFileCollection Files
        {
            get { return (CmsFileCollection)this[""]; }
        }
    }

}
