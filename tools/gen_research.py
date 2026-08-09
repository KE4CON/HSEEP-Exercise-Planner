#!/usr/bin/env python3
"""
gen_research.py — Exercise Planner (working name)
Builds a comprehensive HSEEP research + requirements PDF for the new standalone
project: the FEMA exercise-planning process, every required document/form, the
existing-tool landscape, gaps, and the proposed product spec.
Output: ../docs/HSEEP_Research_and_Requirements.pdf
Sources: FEMA HSEEP 2020 doctrine + FEMA PrepToolkit template library (cited).
"""
import os
from reportlab.lib.pagesizes import letter
from reportlab.lib.units import inch
from reportlab.lib.colors import HexColor, white
from reportlab.lib.styles import ParagraphStyle
from reportlab.platypus import (SimpleDocTemplate, Paragraph, Spacer, Table,
                                TableStyle, PageBreak, HRFlowable, ListFlowable, ListItem)
from reportlab.pdfgen import canvas

NAVY=HexColor('#0f2d52'); BLUE=HexColor('#2d6ab4'); BLUEBG=HexColor('#eef2f7')
GOLD=HexColor('#e0a92e'); LINE=HexColor('#c0cfe0'); CODEBG=HexColor('#f4f6f9')
CODEBD=HexColor('#c7d2e0'); GREEN=HexColor('#1a7a3a'); GREEN_BG=HexColor('#e6f4ea')
AMBER=HexColor('#c8760a'); AMBER_BG=HexColor('#fef3d8'); RED=HexColor('#b82020')
MUTED=HexColor('#4a6080')
PAGE_W,PAGE_H=letter; M=0.7*inch; CW=PAGE_W-2*M

def S(n,**kw):
    b=dict(fontName='Helvetica',fontSize=9.8,leading=13.6,textColor=HexColor('#1a1a1a')); b.update(kw)
    return ParagraphStyle(n,**b)
BODY=S('body',spaceAfter=5)
H1S=S('h1',fontName='Helvetica-Bold',fontSize=15,leading=19,textColor=NAVY,spaceBefore=10,spaceAfter=5)
H2S=S('h2',fontName='Helvetica-Bold',fontSize=11.5,leading=15,textColor=BLUE,spaceBefore=8,spaceAfter=3)
H3S=S('h3',fontName='Helvetica-Bold',fontSize=10,leading=13,textColor=HexColor('#25344a'),spaceBefore=5,spaceAfter=2)
LI=S('li',fontSize=9.8,leading=13.4)
CODES=S('code',fontName='Courier',fontSize=8.5,leading=12,textColor=HexColor('#12233a'))
NOTES=S('note',fontSize=9,leading=12.2)
SMALL=S('small',fontSize=8,leading=10.5,textColor=MUTED)
COVERT=S('ct',fontName='Helvetica-Bold',fontSize=27,leading=31,textColor=white)
COVERS=S('cs',fontSize=13,leading=18,textColor=HexColor('#dfe8f5'))

def P(t,st=BODY): return Paragraph(t,st)
def SP(h=6): return Spacer(1,h)
def HR(): return HRFlowable(width='100%',thickness=0.5,color=LINE,spaceBefore=3,spaceAfter=5)
def bullets(items):
    return ListFlowable([ListItem(Paragraph(x,LI),leftIndent=6) for x in items],
                        bulletType='bullet',leftIndent=14,bulletColor=BLUE)
def steps(items,start=1):
    return ListFlowable([ListItem(Paragraph(x,LI),value=start+i) for i,x in enumerate(items)],
                        bulletType='1',bulletFormat='%s.',leftIndent=16,bulletFontName='Helvetica-Bold')
def Code(lines):
    txt='<br/>'.join((l.replace('&','&amp;').replace('<','&lt;').replace('>','&gt;') or '&nbsp;') for l in lines)
    t=Table([[Paragraph(txt,CODES)]],colWidths=[CW]); t.setStyle(TableStyle([
        ('BACKGROUND',(0,0),(-1,-1),CODEBG),('BOX',(0,0),(-1,-1),0.6,CODEBD),
        ('LEFTPADDING',(0,0),(-1,-1),8),('RIGHTPADDING',(0,0),(-1,-1),8),
        ('TOPPADDING',(0,0),(-1,-1),6),('BOTTOMPADDING',(0,0),(-1,-1),6)])); return t
def Note(text,kind='note'):
    cfg={'note':(BLUE,BLUEBG,'NOTE'),'tip':(GREEN,GREEN_BG,'KEY INSIGHT'),
         'warn':(AMBER,AMBER_BG,'IMPORTANT'),'stop':(RED,HexColor('#fbe9e9'),'CAUTION')}
    c,bg,label=cfg.get(kind,cfg['note'])
    t=Table([[Paragraph('<b>%s.</b> %s'%(label,text),NOTES)]],colWidths=[CW]); t.setStyle(TableStyle([
        ('BACKGROUND',(0,0),(-1,-1),bg),('LINEBEFORE',(0,0),(0,-1),3,c),
        ('LEFTPADDING',(0,0),(-1,-1),9),('RIGHTPADDING',(0,0),(-1,-1),9),
        ('TOPPADDING',(0,0),(-1,-1),6),('BOTTOMPADDING',(0,0),(-1,-1),6)])); return t
def tbl(headers,rows,widths,fs=8.6):
    data=[[Paragraph('<b>%s</b>'%h,S('th',fontSize=fs,textColor=white)) for h in headers]]
    for r in rows: data.append([Paragraph(str(c),S('td',fontSize=fs,leading=11.5)) for c in r])
    t=Table(data,colWidths=widths,repeatRows=1); t.setStyle(TableStyle([
        ('BACKGROUND',(0,0),(-1,0),NAVY),('ROWBACKGROUNDS',(0,1),(-1,-1),[white,BLUEBG]),
        ('GRID',(0,0),(-1,-1),0.5,LINE),('VALIGN',(0,0),(-1,-1),'TOP'),
        ('LEFTPADDING',(0,0),(-1,-1),5),('RIGHTPADDING',(0,0),(-1,-1),5),
        ('TOPPADDING',(0,0),(-1,-1),3.5),('BOTTOMPADDING',(0,0),(-1,-1),3.5)])); return t

class NC(canvas.Canvas):
    def __init__(self,*a,**k): super().__init__(*a,**k); self._saved=[]
    def showPage(self): self._saved.append(dict(self.__dict__)); self._startPage()
    def save(self):
        total=len(self._saved)
        for st in self._saved:
            self.__dict__.update(st); n=self._pageNumber
            if n==1: self._cover()
            else: self._chrome(n,total)
            super().showPage()
        super().save()
    def _cover(self):
        self.setFillColor(NAVY); self.rect(0,0,PAGE_W,PAGE_H,fill=1,stroke=0)
        self.setFillColor(GOLD); self.rect(0,PAGE_H-0.18*inch,PAGE_W,0.18*inch,fill=1,stroke=0)
        self.setFillColor(GOLD); self.rect(M,PAGE_H-3.7*inch,1.5*inch,0.06*inch,fill=1,stroke=0)
    def _chrome(self,n,total):
        self.setFillColor(NAVY); self.rect(0,PAGE_H-0.05*inch,PAGE_W,0.05*inch,fill=1,stroke=0)
        self.setStrokeColor(LINE); self.setLineWidth(0.5); self.line(M,0.55*inch,PAGE_W-M,0.55*inch)
        self.setFont('Helvetica',7.5); self.setFillColor(MUTED)
        self.drawString(M,0.4*inch,'Exercise Planner — HSEEP Research & Requirements')
        self.drawRightString(PAGE_W-M,0.4*inch,'Page %d of %d'%(n-1,total-1))

s=[]
# Cover
s+=[SP(2.15*inch),P('Exercise Planner',COVERT),P('HSEEP Research &amp; Requirements',COVERT),
    SP(0.45*inch),
    P('A complete look at FEMA&rsquo;s exercise-planning process, every required document, '
      'the existing-tool landscape, and a proposed product to simplify it',COVERS),
    SP(1.7*inch),
    P('Working title &bull; new standalone project &bull; author use',S('cd',fontSize=10,textColor=HexColor('#aebfd6'))),
    PageBreak()]

# 0. Executive summary
s+=[P('0.  Executive summary',H1S),HR(),
    P('FEMA exercise planning is governed by <b>HSEEP — the Homeland Security Exercise and Evaluation '
      'Program</b> (current: the 2020 doctrine). It is a standardized, capabilities-based method for '
      'designing, conducting, evaluating, and improving exercises, and it prescribes a specific set of '
      'documents at each stage.',BODY),
    P('The single biggest burden in the process is that the <b>same facts</b> — exercise name, dates, '
      'scope, objectives, core capabilities, participating organizations, and scenario — are re-typed '
      'across five or more separate Word documents (SitMan, ExPlan, C/E Handbook, MSEL, AAR/IP). One late '
      'change means editing every document by hand.',BODY),
    Note('The product thesis is &ldquo;enter once, generate all&rdquo;: one shared data model that '
         'GENERATES every required HSEEP document, instead of storing many copies of the same information. '
         'This is technically straightforward (data modeling + faithful document templating) and targets a '
         'real market gap — the affordable middle ground between FEMA&rsquo;s free-but-gated Exercise '
         'Builder and expensive enterprise suites.','tip')]

# 1. What HSEEP is
s+=[P('1.  What HSEEP is',H1S),HR(),
    P('HSEEP provides a common approach to exercise program management, design and development, conduct, '
      'evaluation, and improvement planning. It is scalable to any organization (federal, state, local, '
      'tribal, territorial, private sector, NGO, volunteer) and any exercise type.',BODY),
    bullets([
      '<b>Current doctrine:</b> the 2020 HSEEP revision (released Feb 2020; a Revision 2 is dated 2025). '
      'It supersedes the April 2013 version.',
      '<b>Terminology update (2020):</b> &ldquo;Elected and Appointed Officials&rdquo; &rarr; '
      '<b>&ldquo;Senior Leaders&rdquo;</b>; the program-planning workshop <b>TEPW</b> &rarr; <b>IPPW</b> '
      '(Integrated Preparedness Planning Workshop); the multiyear <b>TEP</b> &rarr; <b>IPP</b> '
      '(Integrated Preparedness Plan). Field usage of the old terms persists.',
      '<b>Capabilities-based:</b> everything ties back to the 32 <b>Core Capabilities</b> of the National '
      'Preparedness Goal (across Prevention, Protection, Mitigation, Response, Recovery).',
    ])]

# 2. The five phases
s+=[P('2.  The exercise cycle — five phases',H1S),HR(),
    tbl(['PHASE','WHAT HAPPENS'],[
      ['1. Foundation','Set scope; assemble the planning team; align intended objectives to core '
       'capabilities; set schedule &amp; milestones. Program priorities come from the IPPW/IPP.'],
      ['2. Design &amp; Development','The bulk of the work: write SMART objectives, design the scenario, '
       'build all documents (SitMan/ExPlan, C/E Handbook, EEGs, MSEL), plan conduct + evaluation, arrange '
       'logistics. Executed through a sequence of planning meetings.'],
      ['3. Conduct','Setup &rarr; exercise play &rarr; wrap-up (hotwash + participant feedback).'],
      ['4. Evaluation','Evaluators use pre-built Exercise Evaluation Guides (EEGs) tied to capability '
       'targets and critical tasks to capture data; analysis feeds the After-Action Report.'],
      ['5. Improvement Planning','AAR findings become corrective actions with owners and due dates '
       '(the Improvement Plan), tracked to closure and feeding the next cycle&rsquo;s priorities.'],
    ],[1.35*inch,CW-1.35*inch])]

# 3. Exercise types
s+=[P('3.  Exercise types',H1S),HR(),
    P('Two families, ordered simple &rarr; complex. A progressive program sequences them so an organization '
      'doesn&rsquo;t jump to a full-scale exercise too soon.',BODY),
    tbl(['DISCUSSION-BASED (discuss/develop plans)','OPERATIONS-BASED (validate execution)'],[
      ['<b>Seminar</b> — orient to plans/authorities/concepts','<b>Drill</b> — validate one function/'
       'capability in one agency'],
      ['<b>Workshop</b> — like a seminar but produces a tangible product (SOP, plan)','<b>Functional '
       'Exercise (FE)</b> — validate multiple functions at command/EOC level; movement usually simulated; '
       'driven by an MSEL'],
      ['<b>Tabletop (TTX)</b> — facilitated discussion of a scenario, no-fault','<b>Full-Scale (FSE)</b> — '
       'multi-agency; actual mobilization/deployment under ICS; real-time, resource-intensive'],
      ['<b>Game</b> — simulation of operations, often competing teams',''],
    ],[CW/2,CW/2]),
    P('<b>Planning differs sharply:</b> discussion-based exercises are shorter, need fewer control staff '
      '(facilitators + evaluators), and center on a briefing + facilitated discussion. Operations-based '
      'exercises need a full control/evaluation staff, an MSEL of timed injects, safety planning, site '
      'logistics, and extent-of-play agreements.',BODY)]

# 4. Planning meetings
s+=[P('4.  Planning meetings and what each produces',H1S),HR(),
    P('The number of meetings scales to complexity; simple exercises combine them. Standard sequence:',BODY),
    tbl(['MEETING','PRODUCES'],[
      ['Concept &amp; Objectives (C&amp;O)','Agreement on scope, type, priorities; objectives + aligned '
       'core capabilities; target timeframe; planning team; milestone timeline.'],
      ['Initial Planning Meeting (IPM)','Design requirements, assumptions/artificialities, extent of play, '
       'scenario variables; assigns document owners; <b>draft SitMan or ExPlan</b>.'],
      ['Midterm Planning Meeting (MPM)','Reviewed SitMan/ExPlan; draft C/E Handbook incl. EEGs; reviewed '
       'scenario timeline; developed injects; site confirmed.'],
      ['MSEL Meeting (complex only)','The Master Scenario Events List: injects with times, responsible '
       'controllers, target players, expected responses, and the objective/capability each tests.'],
      ['Final Planning Meeting (FPM)','Approved, production-ready documents and logistics. <b>No major '
       'design/scope changes after the FPM.</b>'],
    ],[1.7*inch,CW-1.7*inch])]

# 5. Roles
s+=[P('5.  Key roles',H1S),HR(),
    tbl(['ROLE','RESPONSIBILITY'],[
      ['Exercise Director','Oversees all functions during conduct; debriefs control/eval staff.'],
      ['Planning Team','Designs/develops/conducts/evaluates; assigns document + logistics tasks; members '
       'are &ldquo;trusted agents&rdquo; (not players).'],
      ['Facilitator','Discussion-based: keeps discussion on objectives and on time.'],
      ['Controller','Ops-based: runs play, delivers MSEL injects, monitors pace/safety. Only controllers '
       'direct players. Sub-roles: Senior/Lead, Safety, Assembly-Area.'],
      ['Evaluator','Uses EEGs to record observations; Lead Evaluator sits on the planning team.'],
      ['Players / Observers / Actors / Simulators / VIPs','Players perform real roles; observers watch; '
       'actors add realism; simulators role-play non-participating orgs from the SimCell; VIPs are managed '
       'with observers.'],
    ],[1.7*inch,CW-1.7*inch])]

# 6. Objectives & core capabilities
s+=[P('6.  Objectives, Core Capabilities, and the program plan',H1S),HR(),
    bullets([
      '<b>SMART objectives:</b> Specific, Measurable, Achievable, Relevant, Time-bound. Pick a reasonable '
      'number.',
      '<b>Mapping chain:</b> Program Priorities &rarr; Objectives &rarr; Core Capabilities &rarr; '
      'Capability Targets &rarr; Critical Tasks. The critical tasks drive the EEGs and the MSEL.',
      '<b>POETE</b> (Planning, Organization, Equipment, Training, Exercises) is how each capability is '
      'examined for gaps; the 2020 doctrine frames exercises within the broader Integrated Preparedness '
      'Cycle covering all POETE elements.',
      '<b>Program level:</b> the IPPW (formerly TEPW) sets multi-year priorities; the IPP (formerly '
      'multiyear TEP) schedules exercises + training using the progressive approach.',
    ])]

s+=[PageBreak()]

# 7. Document catalog
s+=[P('7.  The required documents &amp; forms (the core of this research)',H1S),HR(),
    P('Which documents an exercise needs depends on its type. Matrix first, then each document&rsquo;s '
      'purpose and contents.',BODY),
    tbl(['DOCUMENT','DISC.-BASED','OPS-BASED'],[
      ['Situation Manual (SitMan)','Core (TTX/Game)','—'],
      ['Exercise Plan (ExPlan)','Optional','Core'],
      ['Controller/Evaluator (C/E) Handbook','Complex only','Yes'],
      ['Master Scenario Events List (MSEL)','Complex TTX','Yes'],
      ['Exercise Evaluation Guides (EEGs)','Complex TTX','Yes'],
      ['Extent of Play Agreement (XPA)','—','Yes'],
      ['Facilitator Guide / Multimedia deck','Yes','Optional'],
      ['Participant Feedback Form / Sign-in','Yes','Yes'],
      ['After-Action Report / Improvement Plan (AAR/IP)','Yes','Yes'],
    ],[2.9*inch,(CW-2.9*inch)/2,(CW-2.9*inch)/2])]

s+=[P('Design &amp; Development documents',H2S),
    P('<b>Situation Manual (SitMan)</b> — core background for discussion-based exercises; the participant '
      'reference during play. Contents: scope, objectives &amp; core capabilities; assumptions &amp; '
      'artificialities; participant instructions; exercise structure; scenario background; modules with '
      'discussion questions (derived from EEG critical tasks); schedule; appendices (plans, acronyms).',BODY),
    P('<b>Exercise Plan (ExPlan)</b> — the &ldquo;how it runs&rdquo; document for operations-based '
      'exercises, for players/observers. Deliberately excludes detailed scenario (players see it). '
      'Contents: scope, objectives &amp; core capabilities; roles &amp; responsibilities; rules of conduct; '
      'safety (codes/phrases, prohibited activities, weapons policy); logistics; site security; '
      'communications (freqs/channels); schedule; maps.',BODY),
    P('<b>Controller/Evaluator (C/E) Handbook</b> — roles, procedures, and detailed scenario for control '
      '&amp; evaluation staff only. Two named parts: the controller portion (<b>COSIN</b>) and the '
      'evaluation portion (<b>EvalPlan</b>). Contains assignments, detailed scenario, exercise safety plan, '
      'controller communications plan, and evaluation instructions.',BODY),
    P('<b>Master Scenario Events List (MSEL)</b> — the chronological list of injects that drives play. '
      'Each entry: scenario time; event synopsis; responsible controller + instructions; intended player; '
      'expected response; the objective/core capability/target/critical task addressed; and a notes field '
      '(planned vs. actual). Short-form (spreadsheet) and long-form (scripted).',BODY),
    P('<b>Exercise Evaluation Guides (EEGs)</b> — standardized evaluator data-collection tools, one chain '
      'per objective: objective &rarr; core capability &rarr; capability target(s) &rarr; critical tasks, '
      'with space to observe/rate. Feed the AAR.',BODY),
    P('<b>Also:</b> Extent of Play Agreement (XPA); Facilitator Guide; Multimedia presentation (StartEx '
      'deck); Player Handout; Controller/Evaluator packets (condensed, day-of); media/public-affairs '
      'guidance.',BODY)]

s+=[P('Conduct-phase forms',H2S),
    P('Audience-separated <b>briefings</b> (player, C/E, actor, observer, senior leader); '
      '<b>registration/sign-in sheets</b> (name, org, phone, email — retained for follow-up); '
      '<b>waivers</b> (for actors); <b>weapons/safety policy</b>; the <b>Participant Feedback Form</b> '
      '(strengths/areas-for-improvement, feeds the AAR); and <b>hotwash</b>/debrief capture.',BODY)]

s+=[P('Evaluation &amp; Improvement documents',H2S),
    P('<b>After-Action Report / Improvement Plan (AAR/IP)</b> — the capstone. The AAR analyzes performance '
      'per objective/core capability with strengths and areas for improvement; the IP converts each area '
      'into a <b>corrective action with responsible org/POC and due date</b>. Finalized via an After-Action '
      'Meeting (AAM), then corrective actions are tracked to completion. Must conform to the HSEEP template.',BODY)]

s+=[P('Program-management document',H2S),
    P('<b>Integrated Preparedness Plan (IPP / multiyear TEP)</b> — multi-year schedule of exercises + '
      'training tied to common priorities from the IPPW, using the progressive approach.',BODY),
    Note('<b>Where the official templates live:</b> FEMA PrepToolkit — '
         'preptoolkit.fema.gov/web/hseep-resources — as fill-in <b>Word</b> templates (plus PowerPoint '
         'decks and an Excel MSEL), organized in six phase folders, downloadable individually or as one ZIP.','note')]

s+=[PageBreak()]

# 8. Existing tools
s+=[P('8.  Existing tools &amp; the market gap',H1S),HR(),
    tbl(['TOOL','WHAT IT IS','POSITION / GAP'],[
      ['FEMA Exercise Builder (PrepToolkit)','Official free web app; maps to core capabilities, builds '
       'MSELs, exports pre-populated HSEEP Word docs','Authoritative but account-gated, dated UX; planners '
       'still hand-edit exports'],
      ['HSEEP Word/PPT templates','The raw doctrine formats','No data model; all duplication is manual'],
      ['Avalanche TTX (Avalias)','Full-lifecycle TTX design, MSEL, inject delivery, HSEEP+ISO reports','Enterprise, quote-gated (likely costly)'],
      ['Veoci','EM suite with AAR &rarr; corrective-action tracking module','Big-platform overhead; not a doc generator'],
      ['Opsbook','AI scenarios + automated AARs','Corporate BCM framing, not FEMA-doctrine-bound'],
      ['SimulationDeck / ResponseReady / EM*ES','Inject/media simulation, immersion','Conduct-phase only; no SitMan/AAR generation'],
      ['CISA CTEPs / Exercise Starter Kits','Free prebuilt scenario packages','Static content, not tooling'],
    ],[1.55*inch,2.3*inch,CW-3.85*inch]),
    Note('The market splits into (1) free-but-clunky FEMA Exercise Builder, (2) powerful but expensive '
         'enterprise suites, and (3) conduct-only simulation tools. The underserved <b>middle</b> is an '
         'affordable, HSEEP-faithful <b>authoring</b> tool for solo planners and small orgs (jurisdictions, '
         'hospitals, school districts, volunteer/EMCOMM/ARES groups) who mainly need to stop re-typing the '
         'same info across five documents.','tip')]

# 9. Pain points
s+=[P('9.  Pain points the product should solve',H1S),HR(),
    steps([
      '<b>Content duplication</b> across SitMan/ExPlan/C-E Handbook/MSEL/AAR — the #1 burden.',
      '<b>Keeping objectives &harr; core capabilities &harr; EEGs aligned</b> by hand is error-prone.',
      '<b>Building and timing the MSEL</b> and tying each inject to an objective.',
      '<b>Collecting participant feedback</b> and consolidating it into evaluation data.',
      '<b>Writing the AAR/IP and tracking corrective actions</b> over time — usually a one-off with no '
      'lifecycle follow-through.',
      '<b>Version/consistency + sensitivity (FOUO) handling</b> across scattered files.',
      '<b>Cost/access barrier</b> pushing small orgs back to raw Word templates.',
    ])]

# 10. Proposed product
s+=[P('10.  Proposed product — &ldquo;enter once, generate all&rdquo;',H1S),HR(),
    P('<b>MVP (the wedge):</b>',H3S),
    bullets([
      '<b>Single shared exercise data model</b> — metadata, SMART objectives, core capabilities, orgs, '
      'roster, scenario/injects — entered once.',
      '<b>Document generation engine</b> that produces the SitMan, ExPlan, C/E Handbook, MSEL, and AAR/IP '
      'into the official HSEEP Word formats; one edit repopulates every document.',
      '<b>Objective &rarr; Core Capability mapping</b> (picker seeded from the 32 core capabilities), with '
      'SMART enforcement and coverage warnings (objective with no capability; capability never exercised).',
    ]),
    P('<b>Fast follow:</b>',H3S),
    bullets([
      '<b>MSEL timeline builder</b> — visual inject sequencing linked to objectives.',
      '<b>AAR &rarr; Improvement Plan corrective-action tracker</b> — findings &rarr; actions with owners/'
      'due dates, persisted across exercises (the lifecycle piece cheap tools lack).',
      '<b>Roster + feedback capture</b> reused for sign-in, C/E assignment, and participant feedback.',
    ]),
    P('<b>Defer (v2+):</b>',H3S),
    bullets([
      'Live inject delivery during conduct (email/SMS/simulated media) — already served by incumbents.',
      'AI drafting of scenarios/objectives/injects.',
      'Multi-user collaboration + program-level analytics dashboards.',
    ]),
    Note('<b>Feasibility verdict:</b> feasible and well-positioned. The doctrine and template formats are '
         'public and stable; the hard part is faithful document templating, not algorithms. Main risks: '
         'keeping generated docs in step with FEMA template revisions; handling FOUO/sensitivity markings; '
         'and not trying to out-feature enterprise suites on conduct-phase simulation. Differentiate on '
         '<b>price, simplicity, and &ldquo;author once, generate all.&rdquo;</b>','tip')]

# Sources
s+=[P('11.  Primary sources',H1S),HR(),
    bullets([
      'HSEEP 2020 Doctrine (FEMA) — fema.gov/sites/default/files/2020-04/Homeland-Security-Exercise-and-Evaluation-Program-Doctrine-2020-Revision-2-2-25.pdf',
      'HSEEP program page — fema.gov/emergency-managers/national-preparedness/exercises/hseep',
      'HSEEP templates library — preptoolkit.fema.gov/web/hseep-resources',
      'FEMA Exercise Builder — preptoolkit.fema.gov/web/exercise',
      'Exercise &amp; preparedness tools — fema.gov/emergency-managers/national-preparedness/exercises/tools',
      'IPPW/IPP transition guidance (NIMS Alert 32-20; HSEEP IPPW Guide, Oct 2020)',
      'Vendors: avalias.com (Avalanche TTX), veoci.com, juvare.com, calianresponseready.com, orau.org',
    ]),
    SP(8),
    P('Prepared as background for a new standalone project (working title &ldquo;Exercise Planner&rdquo;). '
      'Doctrine terminology reflects the 2020 revision; confirm current template wording against the live '
      'PrepToolkit library before shipping generated documents.',SMALL)]

OUT=os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),
                 'docs','reference','HSEEP_Research_and_Requirements.pdf')
os.makedirs(os.path.dirname(OUT),exist_ok=True)
SimpleDocTemplate(OUT,pagesize=letter,topMargin=0.7*inch,bottomMargin=0.7*inch,
    leftMargin=M,rightMargin=M,title='Exercise Planner — HSEEP Research & Requirements',
    author='James Rospopo KE4CON').build(s,canvasmaker=NC)
print('BUILT:',OUT)
