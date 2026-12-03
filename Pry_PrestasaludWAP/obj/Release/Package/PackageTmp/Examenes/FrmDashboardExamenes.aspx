<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FrmDashboardExamenes.aspx.cs" Inherits="Pry_PrestasaludWAP.Examenes.FrmDashboardExamenes" %>

<!doctype html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width,initial-scale=1" />
    <title>Dashboard de exámenes</title>
    <style>
        * {
            box-sizing: border-box
        }

        body {
            margin: 0;
            background: #f4f7fb;
            color: #233750;
            font: 14px 'Segoe UI',Arial,sans-serif
        }

        .top {
            background: white;
            border-bottom: 1px solid #e2e9f2;
            padding: 18px 32px;
            display: flex;
            justify-content: space-between;
            align-items: center
        }

        .brand {
            font-size: 18px;
            font-weight: 700;
            color: #2379be
        }

        .avatar {
            background: #eaf4ff;
            color: #267bbd;
            border-radius: 24px;
            padding: 9px 14px
        }

        main {
            max-width: 1440px;
            margin: auto;
            padding: 26px 32px
        }

        .notice {
            background: #fff5dc;
            border: 1px solid #f0d58c;
            padding: 11px 16px;
            border-radius: 9px;
            color: #825a10;
            margin-bottom: 22px
        }

        h1 {
            font-size: 26px;
            margin: 0 0 7px
        }

        p {
            color: #728297;
            margin: 0 0 22px
        }

        .filters, .panel, .card {
            background: white;
            border: 1px solid #e5ebf3;
            border-radius: 12px;
            box-shadow: 0 3px 12px #20385804
        }

        .filters {
            padding: 18px;
            display: flex;
            align-items: end;
            gap: 16px;
            margin-bottom: 20px
        }

            .filters > div {
                flex: 1
            }

        label {
            display: block;
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 7px
        }

        input, select, button {
            font: inherit;
            border-radius: 7px;
            border: 1px solid #dbe3ed;
            padding: 10px 12px;
            width: 100%;
            background: white;
            color: #2c435e
        }

        button {
            width: auto;
            cursor: pointer;
            background: #277bbe;
            color: white;
            border-color: #277bbe
        }

        .cards {
            display: grid;
            grid-template-columns: repeat(4,1fr);
            gap: 18px;
            margin-bottom: 22px
        }

        .card {
            padding: 20px
        }

            .card label {
                color: #768398;
                font-weight: 400;
                font-size: 13px
            }

        .value {
            font-size: 32px;
            font-weight: 700;
            display: block;
            margin: 12px 0 8px
        }

        .sub {
            font-size: 12px;
            color: #8795a7
        }

        .blue {
            color: #337fe9
        }

        .green {
            color: #27a476
        }

        .red {
            color: #e46e74
        }

        .purple {
            color: #8b7bd9
        }

        .layout {
            display: grid;
            grid-template-columns: 2fr 1fr;
            gap: 20px;
            margin-bottom: 22px
        }

        .panel {
            padding: 22px;
            min-width: 0
        }

        h2 {
            font-size: 16px;
            margin: 0 0 7px
        }

        .panel p {
            font-size: 12px;
            margin-bottom: 18px
        }

        .legend {
            display: flex;
            gap: 15px;
            font-size: 12px;
            flex-wrap: wrap;
            margin: 10px 0
        }

        .dot {
            display: inline-block;
            width: 9px;
            height: 9px;
            border-radius: 50%;
            margin-right: 6px
        }

        .plot {
            height: 240px;
            display: flex;
            align-items: end;
            gap: 4px;
            border-bottom: 1px solid #e7edf5;
            position: relative;
            background: repeating-linear-gradient(to top,transparent 0,transparent 59px,#f0f4f8 60px)
        }

        .day {
            flex: 1;
            min-width: 0;
            height: 100%;
            display: flex;
            justify-content: end;
            align-items: center;
            flex-direction: column;
            position: relative;
            gap: 2px
        }

        .bar {
            width: 70%;
            max-width: 18px;
            min-height: 0;
            border-radius: 3px 3px 0 0;
            background: #73a8f9
        }

        .day small {
            position: absolute;
            bottom: -20px;
            font-size: 10px;
            color: #8795a7
        }

        .plotwrap {
            padding-bottom: 22px
        }

        .ring {
            width: 180px;
            height: 180px;
            border-radius: 50%;
            margin: 20px auto;
            display: grid;
            place-items: center;
            background: conic-gradient(#27a476 0% 60%,#e46e74 60% 100%)
        }

            .ring > div {
                width: 132px;
                height: 132px;
                background: white;
                border-radius: 50%;
                display: grid;
                place-content: center;
                text-align: center
            }

            .ring b {
                font-size: 28px
            }

            .ring span {
                font-size: 11px;
                color: #8795a7
            }

        table {
            border-collapse: collapse;
            width: 100%;
            font-size: 13px
        }

        th {
            text-align: left;
            color: #718198;
            font-weight: 600;
            background: #f8fafd
        }

        td, th {
            padding: 12px 14px;
            border-bottom: 1px solid #edf1f6
        }

            td.num, th.num {
                text-align: right
            }

        .tablewrap {
            max-height: 360px;
            overflow: auto
        }

        thead {
            position: sticky;
            top: 0
        }

        .badge {
            font-size: 11px;
            background: #eef5fc;
            padding: 5px 9px;
            border-radius: 16px;
            color: #467db3
        }

        .panelhead {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 15px
        }

        .foot {
            font-size: 12px;
            color: #8191a6;
            padding-top: 15px
        }

        @media(max-width:900px) {
            .cards {
                grid-template-columns: repeat(2,1fr)
            }

            .layout {
                grid-template-columns: 1fr
            }

            .filters {
                flex-wrap: wrap
            }

                .filters > div {
                    min-width: 180px
                }

            main {
                padding: 20px
            }

            .top {
                padding: 16px 20px
            }
        }

        @media(max-width:500px) {
            .cards {
                grid-template-columns: 1fr
            }

            .filters > div {
                min-width: 100%
            }

            .value {
                font-size: 28px
            }
        }

        .error {
            color: #b42333;
            background: #fff1f2;
            padding: 12px 16px;
            border: 1px solid #ffd5da;
            border-radius: 8px;
            margin-bottom: 16px;
            display: block
        }

            .error:empty {
                display: none
            }

        .grafico-svg {
            width: 100%;
            height: auto;
            display: block
        }

        .ring-svg {
            width: 200px;
            height: 200px;
            display: block;
            margin: 10px auto
        }

        .filters input[type=submit] {
            width: auto;
            background: #277bbe;
            color: white;
            border-color: #277bbe;
            cursor: pointer
        }

        .estado {
            font-size: 12px;
            color: #7f8fa3
        }

        .value {
            line-height: 1.2
        }

        caption {
            text-align: left;
            font-size: 12px;
            padding: 0 0 8px;
            color: #728297
        }

        .detalle-meses {
            width: 100%;
            table-layout: fixed;
            min-width: 760px
        }

            .detalle-meses th:first-child {
                width: 12%
            }

            .detalle-meses th:not(:first-child) {
                width: 22%
            }

            .detalle-meses th {
                vertical-align: middle;
                text-align: left
            }

            .detalle-meses td {
                vertical-align: middle
            }

            .detalle-meses th, .detalle-meses td {
                padding: 13px 12px
            }

            .detalle-meses tr:last-child td {
                font-weight: 600
            }

        .detalle-barras {
            overflow-x: auto;
            max-height: none
        }

        .hb-cell {
            display: flex;
            align-items: center;
            gap: 10px;
            width: 100%
        }

        .hb-track {
            height: 12px;
            border-radius: 8px;
            background: #eff3f8;
            flex: 1;
            min-width: 0;
            overflow: hidden
        }

        .hb-fill {
            height: 100%;
            border-radius: 8px
        }

        .hb-valor {
            width: 40px;
            flex: 0 0 40px;
            text-align: right;
            color: #344c66;
            font-weight: 600;
            font-variant-numeric: tabular-nums
        }

        .hb-azul {
            background: #73a8f9
        }

        .hb-verde {
            background: #27a476
        }

        .hb-rojo {
            background: #e46e74
        }

        .hb-morado {
            background: #8b7bd9
        }

        .lectura-mes {
            border: 1px solid #dce8f4;
            border-left: 4px solid #3386cc;
            border-radius: 10px;
            background: #f7fbff;
            padding: 16px 20px;
            margin-bottom: 20px
        }

            .lectura-mes strong {
                display: block;
                color: #294a6b;
                font-size: 15px;
                margin-bottom: 6px
            }

            .lectura-mes p {
                margin: 0;
                color: #59718b;
                line-height: 1.6;
                font-size: 13px
            }

        .detalle-meses tr.mes-seleccionado td {
            background: #f1f7ff
        }

            .detalle-meses tr.mes-seleccionado td:first-child {
                border-left: 3px solid #3386cc;
                font-weight: 600
            }

        .panelhead {
            gap: 12px;
            flex-wrap: wrap
        }

        .foot {
            line-height: 1.6
        }

        .hb-track {
            height: 14px
        }

        .grafico-horizontal {
            margin-top: 18px
        }

        .gh-leyenda {
            display: flex;
            gap: 20px;
            flex-wrap: wrap;
            font-size: 12px;
            color: #5e728a;
            margin-bottom: 18px
        }

        .gh-punto {
            display: inline-block;
            width: 11px;
            height: 11px;
            border-radius: 3px;
            margin-right: 6px
        }

        .gh-eje {
            display: flex;
            justify-content: space-between;
            margin: 0 46px 5px 108px;
            font-size: 11px;
            color: #8092a9
        }

        .gh-mes {
            display: grid;
            grid-template-columns: 96px minmax(0,1fr);
            gap: 12px;
            padding: 12px 0;
            border-top: 1px solid #edf1f6;
            align-items: center
        }

            .gh-mes.activo {
                background: #f4f8ff;
                border-radius: 6px
            }

        .gh-nombre {
            text-transform: capitalize;
            font-size: 13px;
            font-weight: 600;
            color: #405970;
            padding-left: 6px
        }

        .gh-series {
            display: grid;
            gap: 5px
        }

        .gh-serie {
            display: flex;
            align-items: center;
            gap: 10px
        }

        .gh-pista {
            flex: 1;
            min-width: 0;
            height: 13px;
            background: repeating-linear-gradient(to right,#f4f6f9 0,#f4f6f9 calc(25% - 1px),#e2e8f0 calc(25% - 1px),#e2e8f0 25%);
            border-radius: 2px;
            overflow: hidden
        }

        .gh-barra {
            height: 100%;
            border-radius: 0 3px 3px 0
        }

        .gh-numero {
            width: 36px;
            flex: 0 0 36px;
            font-weight: 600;
            font-size: 12px;
            color: #405970;
            font-variant-numeric: tabular-nums
        }

        .gh-total {
            display: flex;
            gap: 20px;
            flex-wrap: wrap;
            border-top: 1px solid #dce6f2;
            padding-top: 16px;
            margin-top: 8px;
            font-size: 13px;
            color: #405970
        }

        .gh-azul {
            background: #4f91e9
        }

        .gh-verde {
            background: #2aaa7a
        }

        .gh-rojo {
            background: #e67477
        }

        @media(max-width:500px) {
            .gh-mes {
                grid-template-columns: 72px minmax(0,1fr);
                gap: 8px
            }

            .gh-eje {
                margin-left: 80px
            }

            .gh-nombre {
                font-size: 11px
            }

            .gh-leyenda {
                gap: 10px
            }
        }

        .control-meses {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            color: #526e8d;
            font-size: 13px;
            white-space: nowrap
        }

            .control-meses input[type=checkbox] {
                width: 17px;
                height: 17px;
                flex: 0 0 17px;
                margin: 0;
                cursor: pointer;
                accent-color: #277bbe
            }

            .control-meses label {
                display: inline;
                margin: 0;
                font-size: 13px;
                font-weight: 400;
                cursor: pointer
            }

        .gh-filtro {
            font-size: 12px;
            color: #7e91a8;
            margin: 0 0 14px
        }

        .gh-vacio {
            padding: 24px 16px;
            border: 1px dashed #d9e4f0;
            background: #f8fbff;
            border-radius: 8px;
            color: #627c98;
            line-height: 1.6
        }

        .columnas-mes {
            margin-top: 16px
        }

        .columnas-marco {
            width: 100%;
            overflow-x: auto
        }

        .columnas-svg {
            display: block;
            width: 100%;
            min-width: 740px;
            height: auto
        }

        .columnas-nota {
            font-size: 12px;
            color: #8293a8;
            margin-top: 10px
        }

        .columnas-total {
            display: flex;
            gap: 18px;
            flex-wrap: wrap;
            border-top: 1px solid #e6edf5;
            padding-top: 14px;
            margin-top: 14px;
            font-size: 13px;
            color: #48627d
        }

        .columnas-leyenda {
            display: flex;
            gap: 20px;
            flex-wrap: wrap;
            justify-content: center;
            color: #5e728a;
            font-size: 12px;
            margin-bottom: 10px
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <header class="top">
            <div class="brand">PrestaSalud <span style="font-weight: 400; color: #8191a6">/ Control de exámenes</span></div>
            <div class="avatar">Dashboard</div>
        </header>
        <main>
            <h1>Agendamientos y auditorías</h1>
            <p>Control mensual por fecha programada de la solicitud y decisión vigente de cada paciente.</p>
            <asp:Label ID="LblError" runat="server" CssClass="error" EnableViewState="false" />
            <asp:Panel ID="PnlDashboard" runat="server">
                <div class="filters">
                    <div>
                        <label for="<%= DdlMes.ClientID %>">Mes</label><asp:DropDownList ID="DdlMes" runat="server" /></div>
                    <div>
                        <label for="<%= TxtAnio.ClientID %>">Año</label><asp:TextBox ID="TxtAnio" runat="server" TextMode="Number" min="1753" max="9998" /></div>
                    <div>
                        <label for="<%= DdlCampania.ClientID %>">Campaña</label><asp:DropDownList ID="DdlCampania" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DdlCampania_Changed" /></div>
                    <div>
                        <label for="<%= DdlCanal.ClientID %>">Canal</label><asp:DropDownList ID="DdlCanal" runat="server" /></div>
                    <asp:Button ID="BtnConsultar" runat="server" Text="Consultar" OnClick="BtnConsultar_Click" CausesValidation="false" />
                </div>
                <asp:Panel ID="PnlResultados" runat="server">
                    <p class="estado">
                        <asp:Label ID="LblPeriodo" runat="server" /></p>
                    <div class="cards">
                        <div class="card">
                            <label>Solicitudes agendadas</label><span class="value blue"><asp:Label ID="LblAgendadas" runat="server" /></span><span class="sub">Una solicitud puede incluir titular y codeudor</span></div>
                        <div class="card">
                            <label>Pacientes aceptados</label><span class="value green"><asp:Label ID="LblAceptados" runat="server" /></span><span class="sub">Decisión definitiva vigente</span></div>
                        <div class="card">
                            <label>Pacientes rechazados</label><span class="value red"><asp:Label ID="LblRechazados" runat="server" /></span><span class="sub">Excluye rechazados apelables</span></div>
                        <div class="card">
                            <label>Auditorías definitivas</label><span class="value purple"><asp:Label ID="LblDefinitivas" runat="server" /></span><span class="sub">Aceptados + rechazados por paciente</span></div>
                    </div>
                    <asp:Literal ID="LitLecturaMes" runat="server" />
                    <section class="panel">
                        <div class="panelhead">
                            <h2>Comparativo mensual ·
                                <asp:Label ID="LblAnioDetalle" runat="server" /></h2>
                            <asp:CheckBox ID="ChkMostrarMeses" runat="server" Text="Mostrar los 12 meses" Checked="true" CssClass="control-meses" AutoPostBack="true" OnCheckedChanged="ChkMostrarMeses_Changed" /></div>
                        <asp:Literal ID="LitGraficoMensual" runat="server" />
                        <div class="foot">Las tarjetas corresponden al mes elegido. El gráfico muestra los 12 meses por defecto; puedes desmarcar la opción para ocultar los meses sin movimiento. Los totales siempre corresponden al año completo. El mes elegido se resalta cuando aparece en el gráfico. Las solicitudes y los pacientes son unidades distintas. Los apelables no suman como aceptados ni rechazados. Este reporte agrupa el agendamiento inicial; no añade otra fila por una orden adicional.</div>
                    </section>
                </asp:Panel>
            </asp:Panel>
        </main>
    </form>
</body>
</html>
