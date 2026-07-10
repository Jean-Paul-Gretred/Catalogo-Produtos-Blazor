CREATE OR ALTER PROCEDURE [dbo].[pa_home_destaques]
    @TopCategorias int = 7,
    @TopProdutosPorCategoria int = 12,
    @Dias int = NULL,
    @StatusPedido varchar(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    /*
        Retorna as categorias mais presentes nos pedidos e os produtos
        mais vendidos dentro de cada categoria.

        @StatusPedido = NULL:
            considera todos os pedidos que nao estejam com PV_STATUS = 'Carrinho'.

        @StatusPedido informado:
            considera apenas pedidos com esse status, por exemplo 'Enviado'.
    */

    ;WITH PedidosBase AS
    (
        SELECT p.PV_ID
        FROM dbo.T_PEDIDO_VENDA_SITE p
        WHERE
            (@Dias IS NULL OR p.PV_DATA >= DATEADD(DAY, -@Dias, GETDATE()))
            AND
            (
                (@StatusPedido IS NULL AND ISNULL(p.PV_STATUS, '') <> 'Carrinho')
                OR
                (@StatusPedido IS NOT NULL AND p.PV_STATUS = @StatusPedido)
            )
    ),
    ItensBase AS
    (
        SELECT
            i.PV_ID,
            i.PR_COD,
            i.UN_COD,
            i.IP_QTD_PEDIDA
        FROM dbo.T_ITEM_PEDIDO_VENDA_SITE i
        INNER JOIN PedidosBase p ON p.PV_ID = i.PV_ID
    ),
    ProdutoCategoria AS
    (
        SELECT DISTINCT
            v.PR_COD,
            v.GP_COD
        FROM dbo.V_PRODUTO_GP_TODOS_SITE v
        WHERE ISNULL(v.PR_COD, '') <> ''
          AND ISNULL(v.GP_COD, '') <> ''

        UNION

        SELECT DISTINCT
            p.PR_COD,
            p.GP_COD
        FROM dbo.V_VENDIDO_SITE p
        WHERE ISNULL(p.PR_COD, '') <> ''
          AND ISNULL(p.GP_COD, '') <> ''
    ),
    ItensCategoria AS
    (
        SELECT
            pc.GP_COD,
            g.[GP_DESCRIÇÃO] AS GP_DESCRICAO,
            ib.PV_ID,
            ib.PR_COD,
            ib.UN_COD,
            ib.IP_QTD_PEDIDA,
            pr.PR_DESCRICAO,
            pr.VD_COD_BAR,
            pr.VD_VLR_UNIT,
            pr.PR_COD_FOR,
            pr.PR_MOD_FOR,
            pr.EMB_MASTER
        FROM ItensBase ib
        INNER JOIN ProdutoCategoria pc ON pc.PR_COD = ib.PR_COD
        INNER JOIN dbo.T_GRUPO_PRODUTO g ON g.GP_COD = pc.GP_COD
        INNER JOIN dbo.V_VENDIDO_SITE pr
            ON pr.PR_COD = ib.PR_COD
           AND pr.UN_COD = ib.UN_COD
        WHERE ISNULL(pr.PR_SAI_TAB, '') = 'S'
          AND ISNULL(pr.VD_VENDIDO, '') = 'S'
          AND ISNULL(pr.VD_WEB_EXIBIR, '') = 'S'
          AND ISNULL(pr.PR_DESCRICAO, '') <> ''
    ),
    CategoriaAgg AS
    (
        SELECT
            GP_COD,
            GP_DESCRICAO,
            SUM(IP_QTD_PEDIDA) AS CategoriaQtdVendida,
            COUNT(DISTINCT PV_ID) AS CategoriaTotalPedidos,
            ROW_NUMBER() OVER
            (
                ORDER BY SUM(IP_QTD_PEDIDA) DESC, COUNT(DISTINCT PV_ID) DESC, GP_DESCRICAO ASC
            ) AS RankCategoria
        FROM ItensCategoria
        GROUP BY GP_COD, GP_DESCRICAO
    ),
    TopCategorias AS
    (
        SELECT *
        FROM CategoriaAgg
        WHERE RankCategoria <= @TopCategorias
    ),
    ProdutoAgg AS
    (
        SELECT
            ic.GP_COD,
            ic.PR_COD,
            ic.UN_COD,
            MAX(ic.PR_DESCRICAO) AS PR_DESCRICAO,
            MAX(ic.VD_COD_BAR) AS VD_COD_BAR,
            MAX(ic.VD_VLR_UNIT) AS VD_VLR_UNIT,
            MAX(ic.PR_COD_FOR) AS PR_COD_FOR,
            MAX(ic.PR_MOD_FOR) AS PR_MOD_FOR,
            MAX(ic.EMB_MASTER) AS EMB_MASTER,
            SUM(ic.IP_QTD_PEDIDA) AS ProdutoQtdVendida,
            COUNT(DISTINCT ic.PV_ID) AS ProdutoTotalPedidos,
            ROW_NUMBER() OVER
            (
                PARTITION BY ic.GP_COD
                ORDER BY SUM(ic.IP_QTD_PEDIDA) DESC, COUNT(DISTINCT ic.PV_ID) DESC, MAX(ic.PR_DESCRICAO) ASC
            ) AS RankProduto
        FROM ItensCategoria ic
        INNER JOIN TopCategorias tc ON tc.GP_COD = ic.GP_COD
        GROUP BY ic.GP_COD, ic.PR_COD, ic.UN_COD
    )
    SELECT
        tc.RankCategoria,
        tc.GP_COD,
        tc.GP_DESCRICAO,
        CAST(tc.CategoriaQtdVendida AS decimal(18, 3)) AS CategoriaQtdVendida,
        tc.CategoriaTotalPedidos,
        pa.RankProduto,
        pa.PR_COD,
        pa.UN_COD,
        pa.PR_DESCRICAO,
        pa.VD_COD_BAR,
        pa.VD_VLR_UNIT,
        pa.PR_COD_FOR,
        pa.PR_MOD_FOR,
        pa.EMB_MASTER,
        CAST(pa.ProdutoQtdVendida AS decimal(18, 3)) AS ProdutoQtdVendida,
        pa.ProdutoTotalPedidos
    FROM TopCategorias tc
    INNER JOIN ProdutoAgg pa ON pa.GP_COD = tc.GP_COD
    WHERE pa.RankProduto <= @TopProdutosPorCategoria
    ORDER BY tc.RankCategoria, pa.RankProduto;
END
GO
