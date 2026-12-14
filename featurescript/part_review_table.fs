FeatureScript 2716;
import(path : "onshape/std/geometry.fs", version : "2716.0");

// Part review table: one row per solid part in the Part Studio, with its
// part number, material, mass and bounding box. Cells turn red when a part
// is missing its part number or material, so BOM gaps show up during review.
// Runs inside Onshape, so it costs no API calls.

annotation { "Table Type Name" : "Part review" }
export const partReviewTable = defineTable(function(context is Context, definition is map) returns Table
    precondition
    {
    }
    {
        const columns = [
                tableColumnDefinition("name", "Part"),
                tableColumnDefinition("pn", "Part number"),
                tableColumnDefinition("material", "Material"),
                tableColumnDefinition("mass", "Mass"),
                tableColumnDefinition("x", "Size X"),
                tableColumnDefinition("y", "Size Y"),
                tableColumnDefinition("z", "Size Z")
            ];

        var rows = [];
        for (var body in evaluateQuery(context, qAllModifiableSolidBodies()))
        {
            const name = getProperty(context, { "entity" : body, "propertyType" : PropertyType.NAME });
            const pn = getProperty(context, { "entity" : body, "propertyType" : PropertyType.PART_NUMBER });
            const mat = getProperty(context, { "entity" : body, "propertyType" : PropertyType.MATERIAL });
            const box = evBox3d(context, { "topology" : body, "tight" : true });
            const size = box.maxCorner - box.minCorner;

            var row = {
                "name" : name,
                "x" : size[0],
                "y" : size[1],
                "z" : size[2]
            };

            row.pn = (pn == undefined || pn == "") ? tableCellError("missing", "No part number set") : pn;

            if (mat == undefined)
            {
                row.material = tableCellError("missing", "No material set");
                row.mass = tableCellError("unknown", "Mass needs a material");
            }
            else
            {
                row.material = mat.name;
                row.mass = mat.density * evVolume(context, { "entities" : body });
            }

            rows = append(rows, tableRow(row, body));
        }
        return table("Part review", columns, rows);
    });
