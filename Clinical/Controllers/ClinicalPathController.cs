using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Clinical.Models;

namespace Clinical.Controllers
{
    public class ClinicalPathController : Controller
    {
        public ActionResult StageCon(string patientId = "1001")
        {
            var viewModel = GetClinicalPathViewModel();
            return View(viewModel);
        }

        [HttpPost]
        public ActionResult SelectStage(int stageId)
        {
            var viewModel = GetClinicalPathViewModel();
            viewModel.Stages.ForEach(s => s.IsActive = s.Id == stageId);
            viewModel.CurrentStage = viewModel.Stages.Find(s => s.Id == stageId);
            return Json(viewModel);
        }

        [HttpPost]
        public ActionResult ToggleOrderPackage(string packageId, bool isSelected)
        {
            var viewModel = GetClinicalPathViewModel();
            var package = viewModel.CurrentStage.OrderPackages.Find(p => p.Id == packageId);
            if (package != null)
            {
                package.IsSelected = isSelected;
                package.Orders.ForEach(o => o.IsSelected = isSelected);
            }
            return Json(package);
        }

        [HttpPost]
        public ActionResult ToggleOrderItem(string packageId, string orderId, bool isSelected)
        {
            var viewModel = GetClinicalPathViewModel();
            var package = viewModel.CurrentStage.OrderPackages.Find(p => p.Id == packageId);
            if (package != null)
            {
                var order = package.Orders.Find(o => o.Id == orderId);
                if (order != null)
                {
                    order.IsSelected = isSelected;
                    package.IsSelected = package.Orders.All(o => o.IsSelected);
                }
            }
            return Json(package);
        }

        [HttpPost]
        public ActionResult SaveVariation(Variation variation)
        {
            // 保存变异记录到数据库
            return Json(new { success = true });
        }

        private ClinicalPathViewModel GetClinicalPathViewModel()
        {
            var viewModel = new ClinicalPathViewModel
            {
                Patient = new Patient
                {
                    Name = "张建国",
                    Gender = "Male",
                    Age = 58,
                    MainDiagnosis = "腹腔镜胆囊切除术 (LC)",
                    AdmissionDate = new DateTime(2026, 3, 16),
                    PlannedSurgeryDate = new DateTime(2026, 3, 19),
                    PathwayId = "LC-2026-001"
                },
                CurrentUser = "王德发 主治医师",
                Department = "普通外科一病区",
                AverageHospitalDays = 7.2,
                PredictedDeviation = 0.5,
                CostReductionRate = 12.5,
                Variation = new Variation
                {
                    Id = "VAR-2026-001",
                    HasVariation = false
                }
            };

            viewModel.Stages = new List<Stage>
            {
                new Stage
                {
                    Id = 1,
                    Code = "D1",
                    Name = "入院第1天",
                    Description = "入院评估与基础检查",
                    PlannedDate = new DateTime(2026, 3, 16),
                    IsCompleted = true,
                    CompletionRate = 100,
                    IsActive = false
                },
                new Stage
                {
                    Id = 2,
                    Code = "D2-D3",
                    Name = "术前准备期",
                    Description = "术前常规检验包",
                    PlannedDate = new DateTime(2026, 3, 18),
                    IsCompleted = false,
                    CompletionRate = 65,
                    IsActive = true,
                    OrderPackages = new List<OrderPackage>
                    {
                        new OrderPackage
                        {
                            Id = "order1",
                            Name = "C01: 术前常规检验包",
                            Description = "包含 4 条医嘱",
                            OrderCount = 4,
                            IsSelected = true,
                            IsExpanded = true,
                            IsLocked = false,
                            Orders = new List<OrderItem>
                            {
                                new OrderItem { Id = "order1-1", Name = "血常规、凝血四项、生化全套", Type = "常规项目", IsSelected = true },
                                new OrderItem { Id = "order1-2", Name = "乙肝五项、免疫四项", Type = "传染避错", IsSelected = true },
                                new OrderItem { Id = "order1-3", Name = "血型鉴定、交叉配血", Type = "备血级", IsSelected = true }
                            }
                        },
                        new OrderPackage
                        {
                            Id = "order2",
                            Name = "C02: 术前影像检查包",
                            Description = "包含 3 条医嘱",
                            OrderCount = 3,
                            IsSelected = true,
                            IsExpanded = true,
                            IsLocked = false,
                            Orders = new List<OrderItem>
                            {
                                new OrderItem { Id = "order2-1", Name = "胸部正侧位X线片", Type = "", IsSelected = true },
                                new OrderItem { Id = "order2-2", Name = "腹部超声（肝胆胰脾）", Type = "", IsSelected = true },
                                new OrderItem { Id = "order2-3", Name = "心电图 (ECG)", Type = "", IsSelected = true }
                            }
                        },
                        new OrderPackage
                        {
                            Id = "order3",
                            Name = "C03: 术前准备专科医嘱",
                            Description = "包含 2 条医嘱",
                            OrderCount = 2,
                            IsSelected = false,
                            IsExpanded = false,
                            IsLocked = false,
                            Orders = new List<OrderItem>
                            {
                                new OrderItem { Id = "order3-1", Name = "备皮（上腹部区域）", Type = "", IsSelected = false },
                                new OrderItem { Id = "order3-2", Name = "术前禁食禁饮 (12h)", Type = "", IsSelected = false }
                            }
                        },
                        new OrderPackage
                        {
                            Id = "order4",
                            Name = "C04: 预防性抗菌药物",
                            Description = "由药事系统自动监控",
                            OrderCount = 1,
                            IsSelected = false,
                            IsExpanded = true,
                            IsLocked = false,
                            Orders = new List<OrderItem>
                            {
                                new OrderItem { Id = "order4-1", Name = "头孢唑林钠 (1.0g ivgtt st.)", Type = "抗菌药", IsSelected = false }
                            }
                        },
                        new OrderPackage
                        {
                            Id = "order5",
                            Name = "C05: 营养支持与补液",
                            Description = "待确认",
                            OrderCount = 0,
                            IsSelected = false,
                            IsExpanded = false,
                            IsLocked = true
                        },
                        new OrderPackage
                        {
                            Id = "order6",
                            Name = "C06: 并存病处理医嘱",
                            Description = "若有",
                            OrderCount = 0,
                            IsSelected = false,
                            IsExpanded = false,
                            IsLocked = true
                        }
                    }
                },
                new Stage
                {
                    Id = 3,
                    Code = "D4",
                    Name = "手术日",
                    Description = "手术实施与监护",
                    PlannedDate = new DateTime(2026, 3, 19),
                    IsCompleted = false,
                    CompletionRate = 0,
                    IsActive = false
                },
                new Stage
                {
                    Id = 4,
                    Code = "D5",
                    Name = "术后观察(1)",
                    Description = "术后第一天观察",
                    PlannedDate = new DateTime(2026, 3, 20),
                    IsCompleted = false,
                    CompletionRate = 0,
                    IsActive = false
                },
                new Stage
                {
                    Id = 5,
                    Code = "D6",
                    Name = "术后观察(2)",
                    Description = "术后第二天观察",
                    PlannedDate = new DateTime(2026, 3, 21),
                    IsCompleted = false,
                    CompletionRate = 0,
                    IsActive = false
                },
                new Stage
                {
                    Id = 6,
                    Code = "D7",
                    Name = "出院准备",
                    Description = "出院评估与指导",
                    PlannedDate = new DateTime(2026, 3, 22),
                    IsCompleted = false,
                    CompletionRate = 0,
                    IsActive = false
                },
                new Stage
                {
                    Id = 7,
                    Code = "D8",
                    Name = "出院后随访",
                    Description = "出院后随访管理",
                    PlannedDate = new DateTime(2026, 3, 23),
                    IsCompleted = false,
                    CompletionRate = 0,
                    IsActive = false
                }
            };

            viewModel.CurrentStage = viewModel.Stages.Find(s => s.IsActive);
            return viewModel;
        }
    }
}