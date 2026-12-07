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
        var periodo = $.request.parameters.get('periodo');
        var moneda = $.request.parameters.get('moneda');
        var tiporep = $.request.parameters.get('tiporep');
        var usuario = $.request.parameters.get('usuario');
        var socio = $.request.parameters.get('socio');
        var query;
        var listaresult = [];
        //query = 'CALL '+database+'.MSS_IC_LST_OPERACIONES_PROV (\'51\',\'US$\',\'I\') ';
        
        query = "MSS_IC_LST_FACTURAS_OPERACIONES";
		query = query.replace("{PeriodoID}", periodo);
		query = query.replace("{Moneda}", moneda);
		query = query.replace("{TipoRep}", tiporep);
		query = query.replace("{CodUsuario}", usuario);
		query = query.replace("{CodSocio}", socio);
		var conn = $.hdb.getConnection();
		var fnSell = conn.loadProcedure(database, query);
		var result = fnSell(periodo,moneda,tiporep, usuario, socio);
		var rs = result.$resultSets;
        var ReporteMV = {};
        
        if (rs.length > 0) {
			var allResult = rs[0];
			//var ReporteMV = {};
			var i;
 
			for (i = 0; i < allResult.length; i++) {
 
				ReporteMV = {};
				ReporteMV.DocEntryFac = allResult[i].DocEntryFac;
                ReporteMV.DocNumFac = allResult[i].DocNumFac;
                ReporteMV.DocDate = allResult[i].DocDate;
                ReporteMV.DocEntryDoc = allResult[i].DocEntryDoc;
                ReporteMV.ItemCode = allResult[i].ItemCode;
                ReporteMV.BaseSOL = allResult[i].BaseSOL;
                ReporteMV.IgvSOL = allResult[i].IgvSOL;
                ReporteMV.TotalSOL = allResult[i].TotalSOL;
                ReporteMV.BaseUSD = allResult[i].BaseUSD;
                ReporteMV.IgvUSD = allResult[i].IgvUSD;
                ReporteMV.TotalUSD = allResult[i].TotalUSD;
                ReporteMV.BaseLine = allResult[i].BaseLine;
                ReporteMV.LineNum = allResult[i].LineNum;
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