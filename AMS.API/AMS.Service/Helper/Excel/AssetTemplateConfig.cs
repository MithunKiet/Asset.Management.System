using AMS.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper.Excel
{
    public static class TemplateConfig
    {
        public static readonly Dictionary<TemplateType, (string[] Headers, string[][] DummyData)> Configurations = new()
    {
        {
            TemplateType.IT,
            (
                Headers: [
                  "SAP Code", "Admin Asset Code", "OAS Code", "Assets Status", "Asset Name",
                  "Branch", "Location", "Department", "Make", "Model", "Serial Number",
                  "Purchase Date", "EndOfLife Date","Original Value", "Warranty", "PO No", "Asset Condition",
                  "Remark", "WorkDayId", "AllocationDate"
                ],
                DummyData: [
                  [
                    "SAP001", "ADM001", "OAS001", "In Use", "Laptop", "Noida", "Block A", "IT",
                    "Dell", "Latitude 7490", "SN12345678",
                    "15-05-2022",   // Purchase Date
                    "15-05-2025",   // EndOfLifeDate (36 months warranty)
                    "70000", "3",
                    "PO2022-001", "Working", "Primary work device", "WD001",
                    "20-05-2022"    // AllocationDate
                  ],
                  [
                    "SAP002", "ADM002", "OAS002", "In Stock", "Monitor", "Gurgaon", "Block B", "Admin",
                    "HP", "EliteDisplay E243", "SN87654321",
                    "22-01-2023",   // Purchase Date
                    "22-01-2025",   // EndOfLifeDate (24 months warranty)
                    "15000", "2",
                    "PO2023-050", "Working", "Spare monitor for future allocation", "WD002",
                    "26-01-2023"    // AllocationDate
                  ]
]

            )
        },
        {
            TemplateType.Logistics,
            (
                Headers: [
                    "SAP Code", "Admin Asset Code","Ownership","AcquisitionType","Warehouse","CFA Name","Asset Name", "Brand","AMC", "Model", "Serial Number Based","Serial Number","Quantity",
                    "Purchase Date", "Original Value", "Warranty(in Month)","Location", "Remark"
                ],                                                                  
                DummyData: [
                    [
                        "SAP0001","ADMIN0001","HIL", "Asset", "KOLKATA#(660H-100000)", "SHASHANK TECHNOLOGIES#(V800018122)", "Chair","Neelkamal","Yes", "NK0001", "Yes","DL01AB1234","20", "15-03-2025", "1500", "2","CDC","Dummy Data"
                    ],
                    [
                        "SAP0002","ADMIN0002","Non-HIL", "Rent", "AHMEDABAD#(660E-131200)", "SHREE LAPTOP SOLUTIONS#(V800004720)", "Chair","Neelkamal","No", "NK0002","No","MH02CD5678","20", "20-01-2025", "800", "1","DSC","Dummy Data"
                    ]
                ]
            )
 
        },
        {
            TemplateType.Admin,
            (
                Headers: [
                    "SAP Code", "Admin Code", "Asset Name", "Status", "Office", "Department",
                    "Purchase Date", "Value", "Vendor", "Condition", "Remark", "Assigned To"
                ],
                DummyData: [
                    [
                        "SAP201", "ADM101", "Office Chair", "In Use", "Bangalore", "HR",
                        "05-02-2025", "5000", "Furniture Ltd", "Good", "Ergonomic chair", "EMP101"
                    ],
                    [
                        "SAP202", "ADM102", "Desk", "In Stock", "Chennai", "Finance",
                        "10-01-2025", "12000", "Office Depot", "Excellent", "Spare desk", "EMP102"
                    ]
                ]
            )
        },
        {
            TemplateType.HR,
            (
                Headers: [
                  "SAP Code", "Admin Asset Code", "OAS Code", "Assets Status", "Asset Name",
                  "Branch", "Location", "Department", "Make", "Model", "Serial Number",
                  "Purchase Date", "EndOfLifeDate", "Original Value", "Warranty", "PO No", "Asset Condition",
                  "Remark", "WorkDayId", "AllocationDate"
                ],
                DummyData: [
                  [
                    "SAP001", "ADM001", "OAS001", "In Use", "Laptop", "Noida", "Block A", "IT",
                    "Dell", "Latitude 7490", "SN12345678",
                    "15-05-2022",   // Purchase Date
                    "15-05-2025",   // EndOfLifeDate (36 months warranty)
                    "70000", "3",
                    "PO2022-001", "Working", "Primary work device", "WD001",
                    "20-05-2022"    // AllocationDate
                  ],
                  [
                    "SAP002", "ADM002", "OAS002", "In Stock", "Monitor", "Gurgaon", "Block B", "Admin",
                    "HP", "EliteDisplay E243", "SN87654321",
                    "22-01-2023",   // Purchase Date
                    "22-01-2025",   // EndOfLifeDate (24 months warranty)
                    "15000", "2",
                    "PO2023-050", "Working", "Spare monitor for future allocation", "WD002",
                    "26-01-2023"    // AllocationDate
                  ]
                ]

            )
        },

    };
    }
}
