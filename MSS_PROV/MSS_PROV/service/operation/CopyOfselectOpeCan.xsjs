$.import("MSS_PROV.Functions", "Functions");
$.import("MSS_PROV.Constants","Constants");

var functions = $.MSS_PROV.Functions;
var Constants = $.MSS_PROV.Constants;

var val = functions.res;
var objResponse;
var objError;
var objResult;
var objType;
var objCount = 0;

try
{
    val = functions.validateInput(functions.METHOD_GET, true);

    if (val.success)
    {
        var database  = $.request.parameters.get('database');
        var toper     = $.request.parameters.get('toper');
        var tdoc      = $.request.parameters.get('tdoc');
        var periodos  = $.request.parameters.get('periodos');

        var tabcabecera;
        var tabdetalle;
        var basetype;
        var query;

        // =========================
        // CONFIGURACIÓN POR TIPO
        // =========================

        if (tdoc === 'IEM') // Ingresos entrega mercadería
        {
            tabcabecera = functions.TAB_IN_ENT;
            tabdetalle  = functions.TAB_IN_ENT1;
            basetype    = functions.BASE_TYPE_I_ENTREGA;
        }

        if (tdoc === 'CEM') // Compras entrada mercadería
        {
            tabcabecera = functions.TAB_CS_ENT;
            tabdetalle  = functions.TAB_CS_ENT1;
            basetype    = functions.BASE_TYPE_C_ENTRADA;
        }

        if (tdoc === 'CSD') // Compras solicitud devolución
        {
            tabcabecera = functions.TAB_CS_DME;
            tabdetalle  = functions.TAB_CS_DME1;
            basetype    = functions.BASE_TYPE_C_DEVOL;
        }

        if (tdoc === 'ISD') // Ingresos solicitud devolución
        {
            tabcabecera = functions.TAB_IN_DME;
            tabdetalle  = functions.TAB_IN_DME1;
            basetype    = functions.BASE_TYPE_I_DEVOL;
        }

        // =========================
        // QUERY
        // =========================

        query =
            'SELECT DISTINCT ' +
            '    T."Code", ' +
            '    T."DocDate", ' +
            '    T."U_MSS_IC_NRAEE", ' +
            '    T."DocEntry" ' +
            'FROM ( ' +

            '    SELECT DISTINCT ' +
            '        D."DocEntry", ' +
            '        0 as "Code", ' +
            '        TO_VARCHAR(C."DocDate", \'yyyyMMdd\') AS "DocDate", ' +
            '        D."U_MSS_IC_NRAEE" ' +

            '    FROM ' + database + '."@MSSIC_PINGCOS" O ' +

            '    INNER JOIN ' + database + '.' + tabcabecera + ' D ' +
            '        ON D."DocEntry" = O."U_MSSIC_NUMOP" ' +

            '    INNER JOIN ' + database + '.' + tabdetalle + ' CC ' +
            '        ON D."DocEntry" = CC."DocEntry" ' +

            // '       AND CC."BaseLine" = \'0\' ' +

            '    INNER JOIN ' + database + '.' + tabcabecera + ' C ' +
            '        ON C."DocEntry" = CC."DocEntry" ' +

            '    WHERE O."U_MSSIC_PERIO" IN (' + periodos + ') ' +
            '      AND O."U_MSSIC_ESTAD" IN (\'C\') ' +
            '      AND O."U_MSSIC_PROIC" = \'' + toper + '\' ' +
            '      AND O."U_MSSIC_TDOCU" = \'' + tdoc + '\' ' +
            '      AND D."CANCELED" = \'N\' ' +
            '      AND D."DocStatus" = \'C\' ' +

            ') T';

        // =========================
        // EJECUCIÓN
        // =========================

        val.data = functions.execQuery(query);
        val.size = val.data.length;

        objType   = Constants.SUCCESS_OBJECT_RESPONSE;
        objResult = functions.CreateJSONObject(
            val.status,
            JSON.stringify(val.data),
            1
        );

        objCount = val.size;
    }
    else
    {
        objType = Constants.ERROR_MESSAGE_RESPONSE;

        objResult = functions.CreateJSONMessage(
            -100,
            val.message
        );
    }

    objResponse = functions.CreateResponse(
        objType,
        objResult,
        objCount
    );

    functions.DisplayJSON(objResponse, objType);
}
catch (e)
{
    objType = Constants.ERROR_MESSAGE_RESPONSE;

    objError = functions.CreateJSONMessage(
        -9703000,
        e.message
    );

    objResponse = functions.CreateResponse(
        objType,
        objError,
        1
    );

    functions.DisplayJSON(objResponse, objType);
}