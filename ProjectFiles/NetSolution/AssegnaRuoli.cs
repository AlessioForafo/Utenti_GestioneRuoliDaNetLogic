#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NetLogic;
using FTOptix.NativeUI;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Core;
#endregion

public class AssegnaRuoli : BaseNetLogic
{
    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
    }

    [ExportMethod]
    public void Assegna(string tipoRuolo) //Guest, Administrator, Supervisor
    {
        var guest = Project.Current.Get("Security/Roles/Guest");
        var admin = Project.Current.Get("Security/Roles/Administrator");
        var sup = Project.Current.Get("Security/Roles/Supervisor");
        bool guestRole = false;
        bool adminRole = false;
        bool supRole = false;
        var user = LogicObject.GetVariable("Utente").Value;
        var utente = InformationModel.Get<User>(user);
        //verifico a quali ruoli appartiene l'utente selezionato
        var ruoli = utente.Refs.GetObjects(FTOptix.Core.ReferenceTypes.HasRole, false);
        foreach (var userGroup in ruoli)
        {
            if (userGroup.NodeId == guest.NodeId)
                guestRole = true;
            if (userGroup.NodeId == admin.NodeId)
                adminRole = true;
            if (userGroup.NodeId == sup.NodeId)
                supRole = true;
        }   
            //modifico i ruoli
            switch (tipoRuolo)
            {
                case "Guest":                    
                    if (!guestRole)
                        utente.Refs.AddReference(FTOptix.Core.ReferenceTypes.HasRole, Project.Current.Get("Security/Roles/Guest").NodeId);
                    if (adminRole)                
                        utente.Refs.RemoveReference(FTOptix.Core.ReferenceTypes.HasRole, Project.Current.Get("Security/Roles/Administrator").NodeId);
                    if (supRole)
                        utente.Refs.RemoveReference(FTOptix.Core.ReferenceTypes.HasRole, Project.Current.Get("Security/Roles/Supervisor").NodeId);                    
                    break;
                case "Administrator":
                    if (!guestRole)
                        utente.Refs.AddReference(FTOptix.Core.ReferenceTypes.HasRole, Project.Current.Get("Security/Roles/Guest").NodeId);
                    if (!adminRole)
                        utente.Refs.AddReference(FTOptix.Core.ReferenceTypes.HasRole, Project.Current.Get("Security/Roles/Administrator").NodeId);
                    if (supRole)
                        utente.Refs.RemoveReference(FTOptix.Core.ReferenceTypes.HasRole, Project.Current.Get("Security/Roles/Supervisor").NodeId);
                    break;
                case "Supervisor":
                    if (!guestRole)
                        utente.Refs.AddReference(FTOptix.Core.ReferenceTypes.HasRole, Project.Current.Get("Security/Roles/Guest").NodeId);
                    if (!adminRole)
                        utente.Refs.AddReference(FTOptix.Core.ReferenceTypes.HasRole, Project.Current.Get("Security/Roles/Administrator").NodeId);
                    if (!supRole)
                        utente.Refs.AddReference(FTOptix.Core.ReferenceTypes.HasRole, Project.Current.Get("Security/Roles/Supervisor").NodeId);
                    break;
                default:
                    break;
            }
        

    }

    [ExportMethod]
    public void CheckRuoli()
    {

        foreach (var item in Project.Current.Get("Security/Users").Children)
        {
            var ruoli = item.Refs.GetObjects(FTOptix.Core.ReferenceTypes.HasRole, false);
        }
    }
}
