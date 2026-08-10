using ExercisePlanner.Domain;

namespace ExercisePlanner.Services.Tests;

/// <summary>
/// A fully populated exercise — every collection non-empty and every cross-reference wired — so a
/// round-trip test actually exercises the whole model rather than the handful of fields a minimal
/// fixture would cover.
/// </summary>
internal static class SampleExercise
{
    public static Exercise FullyPopulated()
    {
        var ema = new ParticipatingOrganization
        {
            Name = "McHenry County Emergency Management Agency",
            Acronym = "MCEMA",
            Level = OrganizationLevel.Local,
            Jurisdiction = "McHenry County",
            ExtentOfPlay = "Full participation from the EOC; no field deployment.",
            PointOfContact = "Duty Officer",
            ContactEmail = "duty@example.org",
            ContactPhone = "555-0100"
        };

        var races = new ParticipatingOrganization
        {
            Name = "ESV RACES/ARES",
            Acronym = "ESV",
            Level = OrganizationLevel.NonGovernmental,
            ExtentOfPlay = "Staff the EOC radio room; simulate all traffic."
        };

        var iema = new ParticipatingOrganization
        {
            Name = "Illinois Emergency Management Agency",
            Acronym = "IEMA",
            Level = OrganizationLevel.State
        };

        var radioRoom = new FunctionalGroup { Name = "Radio Room" };
        var publicInformation = new FunctionalGroup { Name = "Public Information" };

        var director = new Participant
        {
            Name = "Exercise Director",
            Role = ParticipantRole.ExerciseDirector,
            Title = "Director",
            OrganizationId = ema.Id,
            Email = "director@example.org",
            Phone = "555-0101"
        };

        var controller = new Participant
        {
            Name = "Lead Controller",
            Role = ParticipantRole.Controller,
            OrganizationId = ema.Id
        };

        var evaluator = new Participant
        {
            Name = "Radio Room Evaluator",
            Role = ParticipantRole.Evaluator,
            OrganizationId = races.Id
        };

        var warningTask = new CriticalTask { Description = "Issue a public warning through IPAWS." };
        var backupTask = new CriticalTask { Description = "Establish backup communications within 30 minutes." };

        var communicationsCapability = new ExerciseCapability
        {
            CoreCapabilityId = CoreCapabilityIds.OperationalCommunications,
            Targets =
            [
                new CapabilityTarget
                {
                    Description = "Maintain communications with all participating agencies for the duration of the outage.",
                    CriticalTasks = [backupTask]
                }
            ]
        };

        var warningCapability = new ExerciseCapability
        {
            CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning,
            Targets =
            [
                new CapabilityTarget
                {
                    Description = "Warn the affected public within 15 minutes of the decision to warn.",
                    CriticalTasks = [warningTask]
                }
            ]
        };

        var communicationsObjective = new ExerciseObjective
        {
            Statement = "By the end of the exercise, the radio room will be able to establish backup "
                + "communications with all participating agencies. We will know it worked because contact "
                + "is confirmed with every agency within 30 minutes of the outage.",
            Notes = "Depends on the repeater being available on exercise day.",
            CoreCapabilityIds = [CoreCapabilityIds.OperationalCommunications]
        };

        var warningObjective = new ExerciseObjective
        {
            Statement = "By the end of the exercise, the PIO will be able to issue a public warning. "
                + "We will know it worked because the warning goes out within 15 minutes of the decision.",
            CoreCapabilityIds = [CoreCapabilityIds.PublicInformationAndWarning]
        };

        var finding = new Finding
        {
            Kind = FindingKind.AreaForImprovement,
            Description = "Backup communications took 41 minutes to establish.",
            Analysis = "The repeater's backup power had not been tested since installation.",
            ObjectiveId = communicationsObjective.Id,
            CoreCapabilityId = CoreCapabilityIds.OperationalCommunications,
            Reference = "County EOP Annex B"
        };

        var strength = new Finding
        {
            Kind = FindingKind.Strength,
            Description = "The warning decision was made quickly and communicated clearly.",
            ObjectiveId = warningObjective.Id,
            CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning
        };

        var lightsOut = new ScenarioModule
        {
            Title = "The lights go out",
            Narrative = "Power fails county-wide at 0900.",
            Events =
            [
                new ScenarioEvent
                {
                    Date = new DateOnly(2026, 9, 12),
                    Time = new TimeOnly(9, 0),
                    Narrative = "Commercial power fails across the northern half of the county."
                },
                new ScenarioEvent
                {
                    Date = new DateOnly(2026, 9, 12),
                    Time = new TimeOnly(9, 30),
                    Narrative = "Cellular service begins to degrade as tower batteries drain."
                }
            ],
            KeyIssues =
            [
                "The EOC is running on generator power with an unknown fuel window.",
                "Commercial telephone and cellular service cannot be relied on."
            ],
            Discussions =
            [
                new ModuleDiscussion
                {
                    FunctionalGroupId = radioRoom.Id,
                    Questions =
                    [
                        "Who decides to activate the EOC?",
                        "How long can the EOC run on generator power?"
                    ]
                }
            ],
            ObjectiveIds = [communicationsObjective.Id]
        };

        var warningPublic = new ScenarioModule
        {
            Title = "Warning the public",
            Narrative = "A boil order must reach the public without commercial power.",
            Events =
            [
                new ScenarioEvent
                {
                    Date = new DateOnly(2026, 9, 12),
                    Time = new TimeOnly(11, 0),
                    Narrative = "The water utility requests a boil order for the affected area."
                }
            ],
            KeyIssues = ["Normal warning channels are unavailable."],
            Discussions =
            [
                new ModuleDiscussion
                {
                    FunctionalGroupId = publicInformation.Id,
                    Questions = ["What warning channels remain available?"]
                }
            ],
            ObjectiveIds = [warningObjective.Id]
        };

        return new Exercise
        {
            Name = "Cascading Outage 2026",
            Type = ExerciseType.FunctionalExercise,
            IsComplex = true,
            Purpose = "Practise keeping the county connected when the power and phones go down.",
            Scope = "A four-hour functional exercise at the county EOC involving EMA and ESV RACES/ARES.",
            StartDate = new DateOnly(2026, 9, 12),
            EndDate = new DateOnly(2026, 9, 12),
            Location = "McHenry County EOC, Woodstock, IL",
            SponsorOrganization = "McHenry County Emergency Management Agency",
            Handling = HandlingMarking.ForOfficialUseOnly,
            MissionAreas = [MissionArea.Response, MissionArea.Recovery],
            ProgramPriorities = ["Strengthen resilient communications.", "Improve public alert and warning."],
            Organizations = [ema, races, iema],
            Participants = [director, controller, evaluator],
            FunctionalGroups = [radioRoom, publicInformation],
            Objectives = [communicationsObjective, warningObjective],
            Capabilities = [communicationsCapability, warningCapability],
            Acronyms = [new AcronymEntry { Acronym = "EOC", Term = "Emergency Operations Center" }],
            Scenario = new Scenario
            {
                Background = "A derecho crosses the county, taking down the commercial power grid.",
                DetailedNarrative = "Control staff only: the outage lasts six hours and the primary "
                    + "repeater fails 90 minutes in.",
                AssumptionsAndArtificialities = "All radio traffic is simulated. No field units deploy.",
                Modules = [lightsOut, warningPublic]
            },
            Schedule =
            [
                new ScheduleItem
                {
                    Date = new DateOnly(2026, 9, 12),
                    StartTime = new TimeOnly(8, 30),
                    EndTime = new TimeOnly(9, 0),
                    Activity = "Registration"
                },
                new ScheduleItem
                {
                    Date = new DateOnly(2026, 9, 12),
                    StartTime = new TimeOnly(9, 0),
                    EndTime = new TimeOnly(10, 30),
                    ModuleId = lightsOut.Id
                },
                new ScheduleItem
                {
                    Date = new DateOnly(2026, 9, 12),
                    StartTime = new TimeOnly(10, 30),
                    EndTime = new TimeOnly(10, 45),
                    Activity = "Break"
                },
                new ScheduleItem
                {
                    Date = new DateOnly(2026, 9, 12),
                    StartTime = new TimeOnly(10, 45),
                    EndTime = new TimeOnly(12, 0),
                    ModuleId = warningPublic.Id
                },
                new ScheduleItem
                {
                    Date = new DateOnly(2026, 9, 12),
                    StartTime = new TimeOnly(12, 0),
                    EndTime = new TimeOnly(12, 30),
                    Activity = "Hotwash"
                }
            ],
            Injects =
            [
                new Inject
                {
                    ScenarioTime = TimeSpan.FromMinutes(0),
                    Synopsis = "County-wide power failure reported.",
                    ControllerInstructions = "Deliver by phone to the EOC manager.",
                    ResponsibleControllerId = controller.Id,
                    IntendedRecipient = "EOC Manager",
                    ExpectedResponse = "EOC activation is ordered.",
                    ObjectiveId = communicationsObjective.Id,
                    CriticalTaskId = backupTask.Id,
                    Notes = "Planned 0900."
                },
                new Inject
                {
                    ScenarioTime = TimeSpan.FromMinutes(90),
                    Synopsis = "Primary repeater goes off the air.",
                    ResponsibleControllerId = controller.Id,
                    IntendedRecipient = "Radio Room",
                    ExpectedResponse = "The radio room shifts to the backup repeater.",
                    ObjectiveId = communicationsObjective.Id,
                    CriticalTaskId = backupTask.Id
                },
                new Inject
                {
                    ScenarioTime = TimeSpan.FromHours(2),
                    Synopsis = "The water utility requests a boil order.",
                    ObjectiveId = warningObjective.Id,
                    CriticalTaskId = warningTask.Id
                }
            ],
            EvaluationGuides =
            [
                new EvaluationGuide
                {
                    ObjectiveId = communicationsObjective.Id,
                    CoreCapabilityId = CoreCapabilityIds.OperationalCommunications,
                    EvaluatorId = evaluator.Id,
                    Observations =
                    [
                        new EvaluationObservation
                        {
                            CriticalTaskId = backupTask.Id,
                            Rating = TaskPerformanceRating.PerformedWithSomeChallenges,
                            Observation = "Backup communications were established, but late."
                        }
                    ]
                },
                new EvaluationGuide
                {
                    ObjectiveId = warningObjective.Id,
                    CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning,
                    Observations =
                    [
                        new EvaluationObservation
                        {
                            CriticalTaskId = warningTask.Id,
                            Rating = TaskPerformanceRating.PerformedWithoutChallenges
                        }
                    ]
                }
            ],
            Findings = [finding, strength],
            CorrectiveActions =
            [
                new CorrectiveAction
                {
                    FindingId = finding.Id,
                    Description = "Test repeater backup power quarterly.",
                    ResponsibleOrganizationId = races.Id,
                    PointOfContact = "Radio Officer",
                    DueDate = new DateOnly(2026, 12, 31),
                    Status = CorrectiveActionStatus.InProgress,
                    Notes = "First test scheduled for October."
                },
                new CorrectiveAction
                {
                    FindingId = finding.Id,
                    Description = "Add the backup repeater to the EOC communications plan.",
                    ResponsibleOrganizationId = ema.Id,
                    DueDate = new DateOnly(2026, 10, 15),
                    Status = CorrectiveActionStatus.Completed,
                    CompletedOn = new DateOnly(2026, 10, 3)
                }
            ]
        };
    }
}
