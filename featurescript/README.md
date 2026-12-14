# FeatureScript review tables

Custom tables that run inside Onshape, so they cost no API calls. Paste a file into a Feature Studio,
then open the Tables panel in any Part Studio (the icon under the view cube) and add the table.

| File | Table | What it shows |
| --- | --- | --- |
| `part_review_table.fs` | Part review | Every solid part: name, part number, material, mass, bounding box. Red cells mark a missing part number or material. Click a row to highlight the part. |

Written for FeatureScript 2716 to match the launcher's authoring brief. Not yet checked in Onshape.
