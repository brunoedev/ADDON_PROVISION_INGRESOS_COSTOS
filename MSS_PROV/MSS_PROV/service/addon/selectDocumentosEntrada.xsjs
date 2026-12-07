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

try{
    val = functions.validateInput(functions.METHOD_GET, true);
    if(val.success){
        var database = $.request.parameters.get('database');
        var anio = $.request.parameters.get('anio');
        var mes = $.request.parameters.get('mes');
        var moneda = $.request.parameters.get('moneda');
        var tiporep = $.request.parameters.get('tiporep');
        var usuario = $.request.parameters.get('usuario');
        var socio = $.request.parameters.get('socio');
        var docentryentrada = $.request.parameters.get('docentryentrada');
        var query;
        var listaresult = []; 
        
        query = "MSS_IC_LST_OPERACIONES_PROVXENTRADA";
		query = query.replace("{anio}", anio);
		query = query.replace("{mes}", mes);
		query = query.replace("{Moneda}", moneda);
		query = query.replace("{TipoRep}", tiporep);
		query = query.replace("{CodUsuario}", usuario);
		query = query.replace("{CodSocio}", socio);
		query = query.replace("{docentryentrada}", docentryentrada);
		var conn = $.hdb.getConnection();
		var fnSell = conn.loadProcedure(database, query);
		var result = fnSell(anio,mes,moneda,tiporep, usuario, socio,docentryentrada);
		var rs = result.$resultSets;
        var ReporteMV = {};
        
        if (rs.length > 0) {
			var allResult = rs[0];
			//var ReporteMV = {};
			var i;
 
			for (i = 0; i < allResult.length; i++) {
 
				ReporteMV = {};
				ReporteMV.Code = allResult[i].Code;
                ReporteMV.U_MSSIC_PERIO = allResult[i].U_MSSIC_PERIO;
                ReporteMV.U_MSSIC_ESREG	 = allResult[i].U_MSSIC_ESREG;			
                ReporteMV.U_MSSIC_NUMOP = allResult[i].U_MSSIC_NUMOP;
                ReporteMV.U_MSSIC_NUMDO = allResult[i].U_MSSIC_NUMDO;
                ReporteMV.U_MSSIC_CCLPR = allResult[i].U_MSSIC_CCLPR;
                ReporteMV.CardName = allResult[i].CardName;
                ReporteMV.ItemName = allResult[i].ItemName;
                ReporteMV.U_MSSIC_FEDOC = allResult[i].U_MSSIC_FEDOC;
                ReporteMV.U_MSSIC_FECONT = allResult[i].U_MSSIC_FECONT;
                ReporteMV.U_MSSIC_FEDEV = allResult[i].U_MSSIC_FEDEV;
                ReporteMV.U_MSSIC_MONED = allResult[i].U_MSSIC_MONED;
                ReporteMV.U_MSSIC_BASEIN = allResult[i].U_MSSIC_BASEIN;
                ReporteMV.U_MSSIC_MOIGVN = allResult[i].U_MSSIC_MOIGVN;
                ReporteMV.U_MSSIC_MONTON = allResult[i].U_MSSIC_MONTON;
                ReporteMV.U_MSSIC_BASEIE = allResult[i].U_MSSIC_BASEIE;
                ReporteMV.U_MSSIC_MOIGVE = allResult[i].U_MSSIC_MOIGVE;
                ReporteMV.U_MSSIC_MONTOE = allResult[i].U_MSSIC_MONTOE;
                ReporteMV.AcctCode  = allResult[i].AcctCode;
                ReporteMV.OcrCode  = allResult[i].OcrCode;
                ReporteMV.OcrCode2  = allResult[i].OcrCode2;
                ReporteMV.OcrCode3  = allResult[i].OcrCode3;
                ReporteMV.OcrCode4  = allResult[i].OcrCode4;
                ReporteMV.OcrCode5  = allResult[i].OcrCode5;
                ReporteMV.Project = allResult[i].Project;
                ReporteMV.U_MSSIC_PROCE	 = allResult[i].U_MSSIC_PROCE;
                ReporteMV.U_MSSIC_ESTAD  = allResult[i].U_MSSIC_ESTAD;
                ReporteMV.U_MSSIC_NASIE = allResult[i].U_MSSIC_NASIE;
                ReporteMV.U_MSSIC_NASIER = allResult[i].U_MSSIC_NASIER;
                ReporteMV.U_MSSIC_COMEN = allResult[i].U_MSSIC_COMEN;
                ReporteMV.U_MSSIC_TDOCU = allResult[i].U_MSSIC_TDOCU;
                ReporteMV.U_MSSIC_USUDO = allResult[i].U_MSSIC_USUDO;
                ReporteMV.InvntItem = allResult[i].InvntItem;
                ReporteMV.ItemCode = allResult[i].ItemCode;
                ReporteMV.U_MSS_TIP = allResult[i].U_MSS_TIP;
                ReporteMV.Comments = allResult[i].Comments;
                ReporteMV.U_SYP_REFERENCE1 = allResult[i].U_SYP_REFERENCE1;
                ReporteMV.U_SYP_REFERENCE2 = allResult[i].U_SYP_REFERENCE2;
                ReporteMV.U_SYP_REFERENCE3 = allResult[i].U_SYP_REFERENCE3;
                ReporteMV.LineNum = allResult[i].LineNum;
                ReporteMV.DocStatus = allResult[i].DocStatus;
                ReporteMV.CANCELED = allResult[i].CANCELED;
				listaresult.push(ReporteMV);
			}
		}
		
        objType = Constants.SUCCESS_OBJECT_RESPONSE;
        objResult = functions.CreateJSONObject(val.status, JSON.stringify(listaresult), 1);
        objCount = listaresult.length;
        
    }else{
        objType = Constants.ERROR_MESSAGE_RESPONSE;
    	objResult = functions.CreateJSONMessage(val.status, val.message);
    }
    
    objResponse = functions.CreateResponse(objType, objResult, objCount);
	functions.DisplayJSON(objResponse, objType);
	
}catch(e){
    objType = Constants.ERROR_MESSAGE_RESPONSE;
	objError = functions.CreateJSONMessage(-9703000, e.message);
	objResponse = functions.CreateResponse(objType, objError, 1);
	functions.DisplayJSON(objResponse,objType);
}