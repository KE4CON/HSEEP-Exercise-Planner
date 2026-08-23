using ExercisePlanner.Domain;

namespace ExercisePlanner.UI.Infrastructure;

/// <summary>
/// A complete, worked example exercise — the "start from an example" content (F16), so a newcomer
/// learns by seeing a filled-in, doctrine-correct exercise instead of a blank page.
/// </summary>
/// <remarks>
/// It is a small, realistic discussion-based (tabletop) exercise with everything wired: SMART
/// objectives mapped to capabilities, organizations and roster, a two-module scenario with discussion
/// questions, a schedule, a few MSEL injects, and an after-action finding with a corrective action —
/// so every generated document comes out populated.
/// </remarks>
public static class ExampleExercise
{
    public static Exercise Build()
    {
        var ema = new ParticipatingOrganization
        {
            Name = "McHenry County Emergency Management Agency",
            Acronym = "MCEMA",
            Level = OrganizationLevel.Local,
            Jurisdiction = "McHenry County"
        };

        var races = new ParticipatingOrganization
        {
            Name = "ESV RACES/ARES",
            Acronym = "ESV",
            Level = OrganizationLevel.NonGovernmental
        };

        var iema = new ParticipatingOrganization
        {
            Name = "Illinois Emergency Management Agency",
            Acronym = "IEMA",
            Level = OrganizationLevel.State
        };

        var radioRoom = new FunctionalGroup { Name = "Radio Room" };
        var publicInfo = new FunctionalGroup { Name = "Public Information" };

        var director = new Participant
        {
            Name = "Alex Rivera",
            Role = ParticipantRole.ExerciseDirector,
            Title = "Deputy EMA Coordinator",
            ExercisePosition = "Exercise Director",
            AssignedVenue = "County EOC",
            OrganizationId = ema.Id,
            Email = "director@example.org",
            Phone = "815-555-0100"
        };

        var controller = new Participant
        {
            Name = "Sam Okafor",
            Role = ParticipantRole.Controller,
            ExercisePosition = "Lead Controller",
            AssignedVenue = "County EOC",
            OrganizationId = ema.Id,
            Email = "controller@example.org"
        };

        var evaluator = new Participant
        {
            Name = "Jordan Blake",
            Role = ParticipantRole.Evaluator,
            ExercisePosition = "Communications Evaluator",
            AssignedVenue = "Radio Room",
            OrganizationId = races.Id,
            Email = "evaluator@example.org"
        };

        var commsTask = new CriticalTask { Description = "Establish backup communications within 30 minutes." };
        var warnTask = new CriticalTask { Description = "Issue a public warning through available channels." };

        var commsObjective = new ExerciseObjective
        {
            Statement = "By the end of the exercise, the radio room will establish backup communications "
                + "with all participating agencies within 30 minutes of the outage.",
            CoreCapabilityIds = [CoreCapabilityIds.OperationalCommunications]
        };

        var warnObjective = new ExerciseObjective
        {
            Statement = "By the end of the exercise, the PIO will issue a public warning within 15 minutes "
                + "of the decision to warn.",
            CoreCapabilityIds = [CoreCapabilityIds.PublicInformationAndWarning]
        };

        var commsFinding = new Finding
        {
            Kind = FindingKind.AreaForImprovement,
            Description = "The backup radio net took 41 minutes to establish.",
            Analysis = "The backup repeater's power had not been tested since installation.",
            ObjectiveId = commsObjective.Id,
            CoreCapabilityId = CoreCapabilityIds.OperationalCommunications,
            Reference = "McHenry County EOP, Annex B (Communications)"
        };

        var lightsOut = new ScenarioModule
        {
            Title = "The lights go out",
            KeyIssues =
            [
                "The EOC is on generator power with an unknown fuel window.",
                "Commercial telephone and cellular service cannot be relied on."
            ],
            Events =
            [
                new ScenarioEvent
                {
                    Date = new DateOnly(2026, 9, 12),
                    Time = new TimeOnly(9, 0),
                    Narrative = "Commercial power fails across the north of the county."
                }
            ],
            Discussions =
            [
                new ModuleDiscussion
                {
                    FunctionalGroupId = radioRoom.Id,
                    Questions = ["What is the backup path to each agency?", "Who staffs the radio room?"]
                }
            ],
            ObjectiveIds = [commsObjective.Id]
        };

        var warnPublic = new ScenarioModule
        {
            Title = "Warning the public",
            KeyIssues = ["Normal warning channels are unavailable."],
            Events =
            [
                new ScenarioEvent
                {
                    Date = new DateOnly(2026, 9, 12),
                    Time = new TimeOnly(11, 0),
                    Narrative = "The water utility requests a boil-water order."
                }
            ],
            Discussions =
            [
                new ModuleDiscussion
                {
                    FunctionalGroupId = publicInfo.Id,
                    Questions = ["What warning channels remain available?"]
                }
            ],
            ObjectiveIds = [warnObjective.Id]
        };

        return new Exercise
        {
            Name = "Cascading Outage 2026",
            Type = ExerciseType.TabletopExercise,
            IsComplex = true,
            Purpose = "Practise keeping the county connected when the power and phones go down.",
            Scope = "A half-day tabletop at the county EOC with EMA and ESV RACES/ARES.",
            ThreatOrHazard = "Technological / long-duration power outage",
            RelevantPlans = "McHenry County EOP, Annex B (Communications), validated 2025.",
            StartDate = new DateOnly(2026, 9, 12),
            EndDate = new DateOnly(2026, 9, 12),
            Location = "McHenry County EOC, Woodstock, IL",
            SponsorOrganization = "McHenry County Emergency Management Agency",
            Handling = HandlingMarking.ForOfficialUseOnly,
            MissionAreas = [MissionArea.Response, MissionArea.Recovery],
            Organizations = [ema, races, iema],
            Participants = [director, controller, evaluator],
            FunctionalGroups = [radioRoom, publicInfo],
            Acronyms = [new AcronymEntry { Acronym = "EOC", Term = "Emergency Operations Center" }],
            Objectives = [commsObjective, warnObjective],
            Capabilities =
            [
                new ExerciseCapability
                {
                    CoreCapabilityId = CoreCapabilityIds.OperationalCommunications,
                    Targets =
                    [
                        new CapabilityTarget
                        {
                            Description = "Maintain communications with all agencies for the outage.",
                            CriticalTasks = [commsTask]
                        }
                    ]
                },
                new ExerciseCapability
                {
                    CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning,
                    Targets =
                    [
                        new CapabilityTarget
                        {
                            Description = "Warn the affected public within 15 minutes.",
                            CriticalTasks = [warnTask]
                        }
                    ]
                }
            ],
            Scenario = new Scenario
            {
                Background = "A derecho crosses the county and takes down the commercial power grid.",
                DetailedNarrative = "Control staff only: the outage lasts six hours and the primary "
                    + "repeater fails 90 minutes in.",
                Modules = [lightsOut, warnPublic]
            },
            Schedule =
            [
                new ScheduleItem
                {
                    StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(9, 0), Activity = "Registration"
                },
                new ScheduleItem
                {
                    StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(10, 30), ModuleId = lightsOut.Id
                },
                new ScheduleItem
                {
                    StartTime = new TimeOnly(10, 45), EndTime = new TimeOnly(12, 0), ModuleId = warnPublic.Id
                }
            ],
            Injects =
            [
                new Inject
                {
                    ScenarioTime = TimeSpan.FromMinutes(0),
                    Synopsis = "County-wide power failure reported.",
                    ResponsibleControllerId = controller.Id,
                    IntendedRecipient = "EOC Manager",
                    ExpectedResponse = "EOC activation is ordered.",
                    ObjectiveId = commsObjective.Id,
                    CriticalTaskId = commsTask.Id
                },
                new Inject
                {
                    ScenarioTime = TimeSpan.FromMinutes(90),
                    Synopsis = "The primary repeater goes off the air.",
                    ResponsibleControllerId = controller.Id,
                    IntendedRecipient = "Radio Room",
                    ExpectedResponse = "The radio room shifts to the backup repeater.",
                    ObjectiveId = commsObjective.Id,
                    CriticalTaskId = commsTask.Id
                }
            ],
            Findings = [commsFinding],
            CorrectiveActions =
            [
                new CorrectiveAction
                {
                    FindingId = commsFinding.Id,
                    Description = "Test the backup repeater's power quarterly.",
                    ResponsibleOrganizationId = races.Id,
                    PointOfContact = "Radio Officer",
                    DueDate = new DateOnly(2026, 12, 31),
                    Status = CorrectiveActionStatus.InProgress
                }
            ]
        };
    }
}
