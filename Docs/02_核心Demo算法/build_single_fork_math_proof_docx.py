from __future__ import annotations

from pathlib import Path

from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.enum.text import (
    WD_ALIGN_PARAGRAPH,
    WD_BREAK,
    WD_TAB_ALIGNMENT,
    WD_TAB_LEADER,
)
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Inches, Pt, RGBColor


OUT = Path(__file__).with_name("PRRR单叉路径规划数学证明.docx")


BLACK = RGBColor(0, 0, 0)
BLUE = RGBColor(31, 78, 121)
GRAY = RGBColor(90, 90, 90)
LIGHT_BLUE = "EAF2F8"
LIGHT_GRAY = "F3F5F7"


def set_east_asia_font(run, font_name: str) -> None:
    run.font.name = font_name
    run._element.rPr.rFonts.set(qn("w:ascii"), font_name)
    run._element.rPr.rFonts.set(qn("w:hAnsi"), font_name)
    run._element.rPr.rFonts.set(qn("w:eastAsia"), font_name)


def set_run(run, font="SimSun", size=12, bold=None, italic=None, color=BLACK) -> None:
    set_east_asia_font(run, font)
    run.font.size = Pt(size)
    run.font.color.rgb = color
    if bold is not None:
        run.bold = bold
    if italic is not None:
        run.italic = italic


def set_para(p, before=0, after=6, line=1.5, align=None) -> None:
    p.paragraph_format.space_before = Pt(before)
    p.paragraph_format.space_after = Pt(after)
    p.paragraph_format.line_spacing = line
    if align is not None:
        p.alignment = align


def add_page_number(paragraph) -> None:
    run = paragraph.add_run()
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    instr = OxmlElement("w:instrText")
    instr.set(qn("xml:space"), "preserve")
    instr.text = " PAGE "
    fld_sep = OxmlElement("w:fldChar")
    fld_sep.set(qn("w:fldCharType"), "separate")
    text = OxmlElement("w:t")
    text.text = "1"
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    run._r.append(fld_begin)
    run._r.append(instr)
    run._r.append(fld_sep)
    run._r.append(text)
    run._r.append(fld_end)


def set_cell_shading(cell, fill: str) -> None:
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = tc_pr.find(qn("w:shd"))
    if shd is None:
        shd = OxmlElement("w:shd")
        tc_pr.append(shd)
    shd.set(qn("w:fill"), fill)


def set_table_borders(table, color="A6A6A6", size="4") -> None:
    tbl_pr = table._tbl.tblPr
    borders = tbl_pr.first_child_found_in("w:tblBorders")
    if borders is None:
        borders = OxmlElement("w:tblBorders")
        tbl_pr.append(borders)
    for edge in ("top", "left", "bottom", "right", "insideH", "insideV"):
        tag = "w:{}".format(edge)
        element = borders.find(qn(tag))
        if element is None:
            element = OxmlElement(tag)
            borders.append(element)
        element.set(qn("w:val"), "single")
        element.set(qn("w:sz"), size)
        element.set(qn("w:space"), "0")
        element.set(qn("w:color"), color)


def set_no_table_borders(table) -> None:
    tbl_pr = table._tbl.tblPr
    borders = tbl_pr.first_child_found_in("w:tblBorders")
    if borders is None:
        borders = OxmlElement("w:tblBorders")
        tbl_pr.append(borders)
    for edge in ("top", "left", "bottom", "right", "insideH", "insideV"):
        tag = "w:{}".format(edge)
        element = borders.find(qn(tag))
        if element is None:
            element = OxmlElement(tag)
            borders.append(element)
        element.set(qn("w:val"), "nil")


def set_cell_width(cell, width_dxa: int) -> None:
    tc_pr = cell._tc.get_or_add_tcPr()
    tc_w = tc_pr.find(qn("w:tcW"))
    if tc_w is None:
        tc_w = OxmlElement("w:tcW")
        tc_pr.append(tc_w)
    tc_w.set(qn("w:w"), str(width_dxa))
    tc_w.set(qn("w:type"), "dxa")


def table_fixed(table, widths_dxa: list[int], border=True) -> None:
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = False
    tbl_pr = table._tbl.tblPr
    tbl_w = tbl_pr.first_child_found_in("w:tblW")
    if tbl_w is None:
        tbl_w = OxmlElement("w:tblW")
        tbl_pr.append(tbl_w)
    tbl_w.set(qn("w:w"), str(sum(widths_dxa)))
    tbl_w.set(qn("w:type"), "dxa")
    for row in table.rows:
        for i, cell in enumerate(row.cells):
            cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
            set_cell_width(cell, widths_dxa[i])
    if border:
        set_table_borders(table)
    else:
        set_no_table_borders(table)


def add_heading(doc, text: str, level: int) -> None:
    style = f"Heading {level}"
    p = doc.add_paragraph(style=style)
    set_para(p, before=14 if level == 1 else 10, after=7 if level == 1 else 5, line=1.2)
    run = p.add_run(text)
    if level == 1:
        set_run(run, font="SimHei", size=16, bold=True, color=BLUE)
    elif level == 2:
        set_run(run, font="SimHei", size=14, bold=True, color=BLUE)
    else:
        set_run(run, font="SimHei", size=12, bold=True, color=BLACK)


def add_body(doc, text: str, after=6) -> None:
    p = doc.add_paragraph()
    set_para(p, after=after, line=1.5)
    run = p.add_run(text)
    set_run(run, size=12)


def add_math(doc, formula: str, number: str) -> None:
    table = doc.add_table(rows=1, cols=2)
    table_fixed(table, [8300, 820], border=False)
    table.rows[0].cells[0].paragraphs[0].alignment = WD_ALIGN_PARAGRAPH.CENTER
    left_run = table.rows[0].cells[0].paragraphs[0].add_run(formula)
    set_run(left_run, font="Cambria Math", size=10.5)
    table.rows[0].cells[1].paragraphs[0].alignment = WD_ALIGN_PARAGRAPH.RIGHT
    right_run = table.rows[0].cells[1].paragraphs[0].add_run(number)
    set_run(right_run, font="Times New Roman", size=11)
    for cell in table.rows[0].cells:
        for p in cell.paragraphs:
            set_para(p, before=2, after=2, line=1.15)


def add_definition(doc, label: str, text: str) -> None:
    p = doc.add_paragraph()
    set_para(p, before=4, after=6, line=1.5)
    r = p.add_run(label + " ")
    set_run(r, font="SimHei", size=12, bold=True, color=BLUE)
    r2 = p.add_run(text)
    set_run(r2, size=12)


def add_proof(doc, lines: list[str]) -> None:
    p = doc.add_paragraph()
    set_para(p, before=2, after=4, line=1.5)
    r = p.add_run("证明：")
    set_run(r, font="SimHei", size=12, bold=True)
    for line in lines:
        p = doc.add_paragraph()
        p.paragraph_format.left_indent = Cm(0.7)
        set_para(p, after=4, line=1.5)
        run = p.add_run(line)
        set_run(run, size=12)
    p.paragraph_format.tab_stops.add_tab_stop(
        Cm(15.0), WD_TAB_ALIGNMENT.RIGHT, WD_TAB_LEADER.SPACES
    )
    run = p.add_run("\t□")
    set_run(run, font="Times New Roman", size=12)


def add_bullets(doc, items: list[str]) -> None:
    for item in items:
        p = doc.add_paragraph(style="List Bullet")
        set_para(p, after=3, line=1.35)
        run = p.add_run(item)
        set_run(run, size=12)


def add_numbered(doc, items: list[str]) -> None:
    for item in items:
        p = doc.add_paragraph(style="List Number")
        set_para(p, after=3, line=1.35)
        run = p.add_run(item)
        set_run(run, size=12)


def build_doc() -> None:
    doc = Document()
    section = doc.sections[0]
    section.page_width = Cm(21.0)
    section.page_height = Cm(29.7)
    section.top_margin = Cm(2.5)
    section.bottom_margin = Cm(2.5)
    section.left_margin = Cm(2.8)
    section.right_margin = Cm(2.6)
    section.header_distance = Cm(1.5)
    section.footer_distance = Cm(1.5)

    styles = doc.styles
    normal = styles["Normal"]
    normal.font.name = "SimSun"
    normal._element.rPr.rFonts.set(qn("w:eastAsia"), "SimSun")
    normal.font.size = Pt(12)

    for style_name in ("Heading 1", "Heading 2", "Heading 3"):
        st = styles[style_name]
        st.font.name = "SimHei"
        st._element.rPr.rFonts.set(qn("w:eastAsia"), "SimHei")
        st.font.color.rgb = BLUE if style_name != "Heading 3" else BLACK
        st.font.bold = True

    header = section.header.paragraphs[0]
    header.alignment = WD_ALIGN_PARAGRAPH.CENTER
    set_para(header, after=0, line=1)
    hrun = header.add_run("单叉 PRRR 晶圆机械手路径规划数学证明")
    set_run(hrun, font="SimSun", size=9, color=GRAY)

    footer = section.footer.paragraphs[0]
    footer.alignment = WD_ALIGN_PARAGRAPH.CENTER
    frun = footer.add_run("第 ")
    set_run(frun, font="SimSun", size=9, color=GRAY)
    add_page_number(footer)
    frun2 = footer.add_run(" 页")
    set_run(frun2, font="SimSun", size=9, color=GRAY)

    title = doc.add_paragraph()
    title.alignment = WD_ALIGN_PARAGRAPH.CENTER
    set_para(title, before=28, after=10, line=1.25)
    tr = title.add_run("第 2 章 单叉 PRRR 晶圆机械手路径规划数学证明")
    set_run(tr, font="SimHei", size=18, bold=True, color=BLACK)

    sub = doc.add_paragraph()
    sub.alignment = WD_ALIGN_PARAGRAPH.CENTER
    set_para(sub, after=22, line=1.2)
    sr = sub.add_run("面向 Godot+C# 程序化动画演示的径向、过渡、直排统一轨迹证明")
    set_run(sr, font="SimSun", size=12, color=GRAY)

    meta = doc.add_table(rows=4, cols=2)
    table_fixed(meta, [2100, 7020], border=True)
    rows = [
        ("文档性质", "数学证明章节 / 后续代码实现依据"),
        ("适用对象", "ProceduralTransferController 单叉单片程序化搬运 Demo"),
        ("版本日期", "2026-07-24"),
        ("核心问题", "消除三段路径可见拐点、段界卡顿与不必要的过慢速度"),
    ]
    for (label, value), row in zip(rows, meta.rows):
        set_cell_shading(row.cells[0], LIGHT_GRAY)
        p0 = row.cells[0].paragraphs[0]
        p0.alignment = WD_ALIGN_PARAGRAPH.CENTER
        set_para(p0, after=0, line=1.2)
        r0 = p0.add_run(label)
        set_run(r0, font="SimHei", size=10.5, bold=True)
        p1 = row.cells[1].paragraphs[0]
        set_para(p1, after=0, line=1.2)
        r1 = p1.add_run(value)
        set_run(r1, size=10.5)

    add_heading(doc, "2.1 研究对象与问题陈述", 1)
    add_body(doc, "本章研究对象为平面 PRRR 型单臂单叉晶圆机械手的程序化搬运动画。目标不是仅生成一条视觉上可达的路径，而是在数学上保证路径段连接处具有足够连续性、工位直排段严格沿工位轴向、径向段保持机构不变量，并使时间参数化满足接近匀速的演示要求。")
    add_body(doc, "现有问题表现为：径向段、过渡段和直排段之间存在可见折点；折点附近速度发生突变或卡顿；为满足关节速度上限而过度拉长总时长，造成动画过慢。以下证明给出后续代码实现必须满足的数学条件。")

    add_heading(doc, "2.2 符号约定与基本假设", 1)
    add_definition(doc, "定义 2-1（坐标系）", "设机械手基座中心为 O，Godot 全局坐标系中的二维位置记为 p ∈ R²。工位进入方向为单位向量 m，工位侧向为单位向量 s，且 m · s = 0。")
    add_definition(doc, "定义 2-2（关节变量）", "设三个转动关节变量为 q = [θ₂, θ₃, θ₄]ᵀ。两段主臂长度分别为 L₁、L₂，当前 Demo 中 L₁ = L₂ = L。片叉承片点相对 Joint4 的工具局部偏置为 r_T。")
    add_math(doc, "φ(q) = θ₂ + θ₃ + θ₄", "(2-1)")
    add_math(doc, "p(q)=O+L₁u(θ₂)+L₂u(θ₂+θ₃)+R(φ)r_T", "(2-2)")
    add_body(doc, "其中 u(α) = [cos α, sin α]ᵀ，R(φ) 为二维旋转矩阵。式 (2-2) 表示承片点，而不是 Joint4 或 EndEffector 根节点。后续路径规划的目标点均指承片点。")

    add_heading(doc, "2.3 径向伸缩不变量", 1)
    add_definition(doc, "假设 2-1（等长主臂）", "在单叉 Demo 中取 L₁ = L₂ = L。若未来改为不等长主臂，本节的严格直线径向伸缩结论不再自动成立，必须重新推导。")
    add_definition(doc, "定义 2-3（径向关节参数）", "径向段采用单参数 σ 表示关节变化：")
    add_math(doc, "q(σ) = [θ₂⁰ + σ, θ₃⁰ - 2σ, θ₄⁰ + σ]ᵀ", "(2-3)")
    add_definition(doc, "引理 2-1（工具姿态不变量）", "按式 (2-3) 运动时，片叉姿态角 φ 保持不变。")
    add_proof(doc, [
        "由式 (2-1) 和式 (2-3) 得 φ(σ) = (θ₂⁰+σ) + (θ₃⁰-2σ) + (θ₄⁰+σ)。",
        "整理得 φ(σ) = θ₂⁰ + θ₃⁰ + θ₄⁰ = φ(0)，因此径向段中工具姿态角恒定。"
    ])
    add_definition(doc, "定理 2-1（径向段承片点沿固定直线运动）", "在 L₁ = L₂ = L 且工具姿态角恒定的条件下，式 (2-3) 产生的腕点沿固定方向直线运动；承片点相对腕点只发生固定姿态平移，因此承片点也沿同一固定直线运动。")
    add_math(doc, "w(σ)-O = Lu(θ₂⁰+σ) + Lu(θ₂⁰+θ₃⁰-σ)", "(2-4)")
    add_math(doc, "w(σ)-O = 2L cos(θ₃⁰/2 - σ) u(θ₂⁰ + θ₃⁰/2)", "(2-5)")
    add_proof(doc, [
        "将二维向量 u(α) 写作复平面形式 exp(iα)。由式 (2-4) 得 w(σ)-O = L exp(i(θ₂⁰+σ)) + L exp(i(θ₂⁰+θ₃⁰-σ))。",
        "提取公共相位 exp(i(θ₂⁰+θ₃⁰/2))，括号内为 exp(i(σ-θ₃⁰/2)) + exp(-i(σ-θ₃⁰/2)) = 2 cos(σ-θ₃⁰/2)。",
        "故 w(σ)-O 的方向恒为 θ₂⁰ + θ₃⁰/2，仅标量长度随 σ 改变。结合引理 2-1，工具偏置 R(φ)r_T 恒定，承片点为腕点加固定向量，因此承片点轨迹仍为固定直线。"
    ])
    add_definition(doc, "推论 2-1（径向段实现约束）", "程序实现中，径向段不得通过任意 IK 插值生成。必须优先使用式 (2-3) 的关节空间参数化，否则会破坏径向直线不变量和关节变化均匀性。")

    add_heading(doc, "2.4 工位几何与直排约束", 1)
    add_body(doc, "设工位轴向距离为 a，侧向偏置为 ℓ，则工位槽位承片中心为：")
    add_math(doc, "p_T = O + a m + ℓ s", "(2-6)")
    add_body(doc, "直排段必须严格沿 m 方向进入或退出工位。设直排安全长度为 h > 0，则直排段起点为：")
    add_math(doc, "p_I = p_T - h m", "(2-7)")
    add_math(doc, "γ_I(λ) = p_I + λ h m,    λ ∈ [0,1]", "(2-8)")
    add_definition(doc, "定理 2-2（直排段轴向必要条件）", "若工位要求片叉直进直出，则直排段轨迹 γ_I 的切向必须满足 γ_I'(λ) ∥ m，且横向投影 s · γ_I(λ) 在整个直排段保持常数。")
    add_proof(doc, [
        "由式 (2-8) 得 γ_I'(λ)=hm，因此切向与 m 平行。",
        "又 s · γ_I(λ) = s · p_I + λh(s · m)。由于 s · m = 0，故 s · γ_I(λ)=s · p_I 为常数。",
        "如果直排段存在横向位移，则 s · γ_I(λ) 不为常数，片叉会在工位口附近斜向进入，违反直进直出约束。"
    ])

    add_heading(doc, "2.5 五次贝塞尔 G² 过渡条件", 1)
    add_body(doc, "非对心工位需要在径向终点 A 与直排起点 B 之间构造过渡段。为同时匹配两端直线的切向和零曲率，采用五次贝塞尔曲线：")
    add_math(doc, "γ_B(t)=Σᵢ₌₀⁵ C(5,i)(1-t)⁵⁻ⁱtⁱPᵢ", "(2-9)")
    add_math(doc, "P₀=A, P₁=A+h₀e_R, P₂=A+2h₀e_R\nP₅=B, P₄=B-h₁m, P₃=B-2h₁m", "(2-10)")
    add_body(doc, "其中 e_R 为真实径向末端切向，m 为工位直排方向，h₀,h₁>0。由五次贝塞尔端点导数公式可得：")
    add_math(doc, "γ_B'(0)=5h₀e_R,  γ_B'(1)=5h₁m", "(2-11)")
    add_math(doc, "γ_B''(0)=20(P₂-2P₁+P₀)=0\nγ_B''(1)=20(P₅-2P₄+P₃)=0", "(2-12)")
    add_definition(doc, "定理 2-3（五次控制点构造的 G² 性）", "按式 (2-10) 构造控制点时，过渡段与径向、直排两条零曲率直线在端点处位置连续、切向连续且曲率连续。")
    add_proof(doc, [
        "式 (2-11) 表明过渡段起点切向严格平行于 e_R，终点切向严格平行于 m，因此两侧满足 G¹ 连续。",
        "式 (2-12) 表明过渡段两端二阶导数为零。由于一阶导数非零，两端曲率均为零。",
        "径向段与直排段均为直线，曲率恒为零，故拼接点左右曲率相等，达到 G² 连续。任何主动旋转 e_R 的做法都会破坏第一步。"
    ])

    add_heading(doc, "2.6 单次平滑拐点的必要性", 1)
    add_body(doc, "令目标点 T 位于基座到工位的径向射线上，A=O+ρe_R，T=O+Re_R。保留长度 h>0 的直排段后，B=T-hm，因此：")
    add_math(doc, "B-A=(R-ρ)e_R-hm", "(2-13)")
    add_math(doc, "cross(e_R,B-A)=-h·cross(e_R,m)", "(2-14)")
    add_definition(doc, "定理 2-4（当前工位几何下拐点必要性）", "当 e_R 与 m 不平行且 h>0 时，连接 A、B 并固定两端切向 e_R、m 的正则曲线，不能始终以同一方向单调转向；曲率至少需要一次平滑反号。")
    add_proof(doc, [
        "若曲率不反号，则曲线切向角从 e_R 到 m 单调变化，所有单位切向均位于 e_R 与 m 张成的凸锥内。",
        "曲线位移 B-A 是正速度对单位切向的积分，因此也必须位于该凸锥内，即应能写为 e_R 与 m 的非负线性组合。",
        "式 (2-13) 中 m 的系数为 -h<0，且 e_R、m 不平行，所以 B-A 位于上述凸锥之外，产生矛盾。",
        "因此不能把曲率反号一概认定为错误。工程目标应是只允许一次正则、连续的反号，并消除段界切向或曲率跳变。"
    ])

    add_heading(doc, "2.7 控制柄搜索与正则性判据", 1)
    add_body(doc, "实现固定 A、B、e_R、m，仅搜索式 (2-10) 中的 h₀、h₁。候选必须满足：一阶导数不退化、沿总体弦向不明显倒退、折线采样不自交、曲率反号次数不超过一次。")
    add_math(doc, "J=4L_c max|κ|+2L_cΣ|Δκ|\n  +0.4(L_B-L_c)/L_c+0.05N_inflection", "(2-15)")
    add_definition(doc, "命题 2-1（搜索目标）", "在满足直排安全长度和式 (2-10) 的硬约束后，最小化式 (2-15) 可优先获得低峰值曲率、低曲率变化且只有必要单次拐点的过渡路径。")
    add_body(doc, "若离散搜索没有找到正常候选，兜底路径仍保持式 (2-10) 的真实端点切向和 G² 结构，并输出 BezierPlannerWarning；不得再通过旋转起点切向隐藏不可行性。")

    add_heading(doc, "2.8 统一弧长时间参数化与速度证明", 1)
    add_body(doc, "设完整几何路径为 γ(u)，u∈[0,1]，它由径向、过渡和直排段拼接而成，并已满足 G² 连续。定义累计弧长函数：")
    add_math(doc, "S(u)=∫₀ᵘ ||γ'(ξ)|| dξ,    L_total=S(1)", "(2-16)")
    add_definition(doc, "定理 2-5（按弧长推进可消除段界速度突变）", "若动画进度按弧长而不是按各段局部参数推进，则承片点线速度大小由全局速度函数 v(t) 控制，不会因进入某一段而自动降速。")
    add_proof(doc, [
        "令实际路径参数 u(t)=S⁻¹(r(t))，其中 r(t) 为已行进弧长。",
        "由链式法则得 dγ/dt = γ'(u) · du/dt。又由 S'(u)=||γ'(u)|| 可得 du/dt = r'(t)/||γ'(u)||。",
        "因此 ||dγ/dt|| = r'(t)。若 r'(t) 连续，则承片点速度连续。段界不再具有独立的缓入缓出，因此不会出现“高速、低速、高速”的段界节拍。"
    ])
    add_body(doc, "这说明程序中不应对径向、过渡、直排三段分别执行 smoothstep。若需要演示级缓入缓出，只能对完整路径的 r(t) 做一次全局 S 曲线，或在起点和终点设置速度过渡。")

    add_heading(doc, "2.9 末端速度坡道与经验安全系数审计", 1)
    add_body(doc, "设 Slider 给出的末端巡航速度为 V，首尾坡道时长为 t_r。加速段使用半余弦速度：")
    add_math(doc, "v(t)=V[1-cos(πt/t_r)]/2,  0≤t≤t_r", "(2-17)")
    add_math(doc, "r(t)=V[t/2-t_r sin(πt/t_r)/(2π)]", "(2-18)")
    add_body(doc, "当总长度 L≥Vt_r 时，两端坡道合计行程为 Vt_r，总时长为：")
    add_math(doc, "T=L/V+t_r", "(2-19)")
    add_definition(doc, "推论 2-2（统一速度曲线）", "径向、过渡、直排三段共享同一个 r(t)，只在完整路径首尾改变速度，因此段界不会产生独立的减速或停顿。")
    add_body(doc, "旧实现使用 T_req=(max|dq/dτ|/Ω)×1.18。系数 1.18 没有由关节误差、控制周期或离散采样上界推导，只是经验余量；它把实际峰值压到 Ω/1.18≈0.847Ω，并把局部几何异常放大为整条路径减速。当前动画实现删除该系数和整条关节峰值拉伸逻辑。真实设备版本必须使用独立的关节速度、加速度和跃度限制重新时间参数化。")

    add_heading(doc, "2.10 面向代码实现的判据", 1)
    add_body(doc, "后续修改 ProceduralTransferController 时，建议将下列条件作为路径规划器的验收准则。")
    criteria = doc.add_table(rows=1, cols=3)
    table_fixed(criteria, [1800, 4100, 3220], border=True)
    headers = ["判据", "数学表达", "工程含义"]
    for i, head in enumerate(headers):
        set_cell_shading(criteria.rows[0].cells[i], LIGHT_BLUE)
        p = criteria.rows[0].cells[i].paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        set_para(p, after=0, line=1.15)
        r = p.add_run(head)
        set_run(r, font="SimHei", size=10.5, bold=True)
    rows = [
        ("径向不变量", "q(σ)=[θ₂+σ, θ₃-2σ, θ₄+σ]ᵀ", "径向段不能退化成任意 IK 直线插值"),
        ("直排约束", "s·γ_I(λ)=constant", "进入工位时只能沿工位轴向运动"),
        ("段界连续", "位置、切向、曲率连续（G²）", "消除绿色/黄色/蓝色段界硬拐点和曲率冲击"),
        ("单次拐点", "N_inflection≤1", "允许几何必需的平滑反号，禁止多次摆动和自交"),
        ("匀速感", "||dγ/dt||=r'(t)", "按整条路径弧长推进，不按段单独降速"),
        ("速度语义", "V=dr/dt（巡航段）", "Slider 控制演示坐标中的末端弧长速度 px/s"),
    ]
    for row_data in rows:
        row = criteria.add_row()
        for i, value in enumerate(row_data):
            p = row.cells[i].paragraphs[0]
            set_para(p, after=0, line=1.2)
            r = p.add_run(value)
            set_run(r, font="Cambria Math" if i == 1 else "SimSun", size=9.5)

    add_heading(doc, "2.11 推荐算法流程", 1)
    add_numbered(doc, [
        "读取工位参数，构造 m、s、p_T，并确定直排安全长度 h_safe。",
        "使用径向不变量生成 Home 到径向终点 A 的关节路径，并保留真实径向末端切向 e_R。",
        "按式 (2-10) 构造五次贝塞尔候选，在 h₀、h₁ 网格中搜索。",
        "拒绝导数退化、弦向倒退、自交和两次以上曲率反号，最小化式 (2-15)。",
        "对径向 FK 路径、五次贝塞尔和直排线分别建立局部弧长表，再拼成全局累计弧长。",
        "用式 (2-17) 至式 (2-19) 生成一次全局速度曲线，按弧长反查局部参数。",
        "过渡段片叉朝向使用五次 smoothstep，径向和直排边界处角速度、角加速度均为零。"
    ])

    add_heading(doc, "2.12 本章结论", 1)
    add_bullets(doc, [
        "五次贝塞尔控制点必须保持真实径向切向和直排切向，并在两端令二阶导数为零。",
        "当前几何下单次曲率反号通常是必要条件；错误的是多次摆动、段界折角和曲率冲击。",
        "径向关节参数到末端距离不是线性关系，弧长表必须使用真实 FK 位置建立。",
        "末端速度 Slider 应直接控制 px/s，并通过全局半余弦坡道与弧长反查实现段间匀速。",
        "经验系数 1.18 没有严格误差模型，不应继续影响动画时长；真实机械安全约束需独立建模。"
    ])

    add_heading(doc, "2.13 后续代码落地清单", 1)
    add_body(doc, "本节给出从数学证明到 ProceduralTransferController 的最低限度落地清单。后续修改代码时，应先逐条满足这些检查项，再调节 UI 参数。")
    checklist = doc.add_table(rows=1, cols=3)
    table_fixed(checklist, [2200, 3300, 3620], border=True)
    headers = ["代码位置", "必须满足的数学条件", "验证方式"]
    for i, head in enumerate(headers):
        set_cell_shading(checklist.rows[0].cells[i], LIGHT_BLUE)
        p = checklist.rows[0].cells[i].paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        set_para(p, after=0, line=1.15)
        r = p.add_run(head)
        set_run(r, font="SimHei", size=10.5, bold=True)
    impl_rows = [
        ("BuildPath", "五次 G² 控制点与 h₀/h₁ 搜索", "禁止改写径向切向；候选最多一次曲率反号"),
        ("PathSegment", "保存五次控制点和真实 FK/曲线弧长表", "绘制线和执行路径来自同一几何函数"),
        ("SamplePath", "全局 r(t)→段弧长→局部参数", "段界处不执行局部 smoothstep 或重新计时"),
        ("Orientation", "q(t)=10t³-15t⁴+6t⁵", "过渡段两端角速度和角加速度为零"),
        ("Speed UI", "EndEffectorSpeedPxPerSecond", "100-1200 px/s；不声称是真实关节安全上限"),
    ]
    for row_data in impl_rows:
        row = checklist.add_row()
        for i, value in enumerate(row_data):
            p = row.cells[i].paragraphs[0]
            set_para(p, after=0, line=1.18)
            r = p.add_run(value)
            set_run(r, font="Cambria Math" if i == 1 else "SimSun", size=9.3)

    doc.core_properties.title = "PRRR 单叉晶圆机械手路径规划数学证明"
    doc.core_properties.subject = "径向、过渡、直排三段路径连续性与速度参数化证明"
    doc.core_properties.author = "Codex"
    doc.save(OUT)


if __name__ == "__main__":
    build_doc()
    print(OUT)
