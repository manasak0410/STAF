using Aras.TAF.Core.Selenium;
using OpenQA.Selenium;

namespace Aras.STAF.Tests.Elements
{
    public class RelationshipGridCustomElements : TargetDecorator
    {
        protected override ITarget InternalTarget =>
            Target.The("Relationship Grid Add Item button")
                .LocatedBy(By.XPath("//span[@role='button' and @title='Add Item']"));
    }
}