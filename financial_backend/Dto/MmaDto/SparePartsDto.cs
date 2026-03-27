using garmentsiq.Models;
using Microsoft.OpenApi.Any;

namespace garmentsiq.Dto
{
    public class SparePartsDto
    {
        public int PartId { get; set; }
        public string? Parts { get; set; }
        public bool IsActive { get; set; }
        public string? PartName { get; set; }
        public DateTime? CrDt { get; set; }
        public Guid CrBy { get; set; }
        public DateTime? EditDt { get; set; }
        public Guid EditBy { get; set; }
    }
 public class RepairInfoDto
    {
         public int RepairId { get; set; }  
        public int UserId { get; set; }
        public int CompId { get; set; }
        public string? DamagePart { get; set; }
        public string? PartsName { get; set; }
        public string? UnitName { get; set; }
        public string? TechResponsPhone { get; set; }
        public string? ProblemDescription { get; set; }
        public bool AvailableInHouse { get; set; }
        public bool RepairableInHouse { get; set; }
        public bool PurchaseNew { get; set; }
        public string? PartsPriority { get; set; }
        public string? RootCause { get; set; }
        public int MachineID { get; set; }
        public string? MachineName { get; set; }
        public string? MachineCode { get; set; }
        public string? MachineType { get; set; }


            public string? PMApvStatus { get; set; }
        public DateTime? PMApvDt { get; set; }
        public int? PMUserId { get; set; }

        public string? DGMApvStatus { get; set; }
        public DateTime? DGMApvDt { get; set; }
        public int? DGMUserId { get; set; }

        public bool? IsReceived { get; set; }
        public DateTime? RecvDt { get; set; }

        public string? Status { get; set; }

        public string? TechInChargeAppStatus { get; set; }
        public DateTime? TechInChargeAppDate { get; set; }
        public int TechInChargeId { get; set; }
        public int? TechResponsId { get; set; }
        public string? TechResponsName { get; set; }


        
        public string? TechnicalOfficerAppStatus { get; set; }
        public DateTime? TechnicalOfficerAppDate { get; set; }
        public int TechnicalOfficerAppId { get; set; }




        public string? TechnicalManagerAppStatus { get; set; }
        public DateTime? TechnicalManagerAppDate { get; set; }
        public int TechnicalManagerAppId { get; set; }

        public List<SparePartDto> SpareParts { get; set; } = new List<SparePartDto>();

        public int? CrBy { get; set; }
        public int? EditBy { get; set; }
        public DateTime? CrDt { get; set; }
        public DateTime? EditDt { get; set; }
        public string? StoreSPIssuedPerson { get; set; }
        public string? StoreDeliveryChallanNo { get; set; }
        public DateTime? StoreDeliveryDate { get; set; }
        public int? StoreissueCreatedById { get; set; }
 
   
            public MachineComplain? compliandetails { get; set; }

        public int? RecvPersonId { get; set; }
        public bool? RecvPerIsReceivedsonId { get; set; }
       

        public DateTime? DGMRejectDate { get; set; }
            public string?        DGMremarks { get; set; }

            public DateTime?    PMRejectDate { get; set; }
              public string?       PMremarks { get; set; }

            public DateTime?    TechnicalOfficerRejectDate { get; set; }
                public string?     TechnicalOfficerremarks { get; set; }

          public DateTime?      TechnicalManagerRejectDate { get; set; }
              public string?       TechnicalManagerremarks    { get; set; }

            public DateTime?     TechInChargeRejectDate { get; set; }
              public string?       TechInChargeremarks  { get; set; }


        //    public int? ComplainCompId { get; set; }
        // public DateTime? ComplainIssueDate { get; set; }
        // public int? ComplainZoneId { get; set; }
        // public int? ComplainMachineId { get; set; }
        // public int? ComplainOperatorId { get; set; }
        // public string? ComplainShift { get; set; }
        // public string? ComplainIssueType { get; set; }
        // public string? ComplainIssueDescription { get; set; }
        // public string? ComplainStatus { get; set; }
        // public string? ComplainRepairRemarks { get; set; }
        // public DateTime? ComplainRepairStartTime { get; set; }
        // public DateTime? ComplainRepairEndTime { get; set; }
    }

    public class SparePartDto
    {
        public int SparePartId { get; set; }
        public int RepairId { get; set; }
        public int PartId { get; set; }
        public int Qty { get; set; }
        public string? PartsName { get; set; }

        public bool?  AvailableINStore { get; set; }
        public int?            PartsAvailableStore { get; set; }
        public   string?         Remarks { get; set; }
        public int?            RevisedRemarkedby    { get; set; }
         public string?           RevisedRemarkedbyName      { get; set; }
         public string? PartsAvailableStoreName { get; set; } 
        

    }



    public class RepairApprovalDto
    {
        public int RepairId { get; set; }
        public int ApprovalEmpId { get; set; }
        public string ApprovalStatus { get; set; } = string.Empty;
        public string ApprovalType { get; set; } = string.Empty;
        // PM | DGM | TECH
    }


    public class RepairApprovalRejectDto
{
    public int RepairId { get; set; }
    public string ApprovalType { get; set; } = null!;
    public int ApprovalEmpId { get; set; }
    public string Remarks { get; set; } = null!;
}



            public class RepairApprovalFilterDto
            {
                public string ApprovalType { get; set; } = default!;
                public string? UserId { get; set; }
                public string? CompId { get; set; }
                public int? UnitId { get; set; } = null;
            }

public class RepairApprovalWaitingDto
{
    public int RepairId { get; set; }
    public string ApprovalType { get; set; } = string.Empty;
    public string? Status { get; set; } = "WAITING";
}

public class StoreDetailsDto
{
    public int RepairId { get; set; }
    public string? SpChallanNo { get; set; }
    public string? SpIssuedBy { get; set; }
    public int? UserId { get; set; } // Replace with actual current user ID if available, e.g., userId
}



public class StoreDetailsPartsDto
{
    public int? SparePartId { get; set; }
    public int UserId { get; set; }
    public int RepairId { get; set; }
    public int? PartId { get; set; }
    public bool AvailableINStore { get; set; }
    public int? PartsAvailableStore { get; set; }
    public string? Remarks { get; set; }
}


public class SpReceiveCategoryDto
{
    public int RepairId { get; set; }
    public bool? SpReceiveCategory { get; set; } 
    public int UserId { get; set; }
}


}