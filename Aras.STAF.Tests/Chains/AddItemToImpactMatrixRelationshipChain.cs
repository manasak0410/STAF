
/*
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using OpenQA.Selenium;

private void AddItemToImpactMatrixRelationship()
{
    var relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);

    var relFrame = RelationshipGridElements
        .RelationshipToolbarOf(relationship)
        .GetFrame();

    var addItemButton =
        Target.The("Add Item button in Impact Matrix")
            .LocatedBy(By.Id("SALTkA7_Aras_Tbi_new"))
            .RelativeTo(relFrame);

    Actor.AttemptsTo(
        Click.On(addItemButton)
    );
}*/