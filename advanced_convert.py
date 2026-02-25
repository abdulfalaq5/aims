import re
import csv

inputFile = "backup-0225-GIS.sql"
outputFile = "insert_gis_layers_sqlserver.sql"

with open(inputFile, "r", encoding="utf-8") as f:
    lines = f.readlines()

output_lines = []
output_lines.append("USE [aims];")
output_lines.append("GO")
output_lines.append("SET IDENTITY_INSERT [dbo].[gis_layers] ON;")
output_lines.append("GO")

target_lines = lines[39:229]
inserts_count = 0
for line in target_lines:
    if line.startswith("INSERT INTO public.gis_layers VALUES"):
        match = re.search(r"VALUES\s*\((.*)\);", line)
        if match:
            inner = match.group(1)
            
            # Simple custom parser for SQL values separated by comma
            # Can be numbers, NULL, or single quoted strings
            args = []
            curr = ""
            in_string = False
            i = 0
            while i < len(inner):
                c = inner[i]
                if c == "'":
                    if in_string:
                        # check if next is also quote
                        if i + 1 < len(inner) and inner[i+1] == "'":
                            curr += "''"
                            i += 1
                        else:
                            in_string = False
                            curr += "'"
                    else:
                        in_string = True
                        curr += "'"
                elif c == ',' and not in_string:
                    args.append(curr.strip())
                    curr = ""
                else:
                    curr += c
                i += 1
            args.append(curr.strip())
            
            if len(args) >= 8:
                id_val = args[0]
                layer_name = args[1]
                geo_json = args[2]
                created_at = args[3]
                updated_at = args[4]
                group_type = args[5]
                geo_type = args[6]
                color = args[7]
                
                # C# properties map to SQL Server columns
                # gis_layers has [id], [layer_name], [group_type], [color], [updated_at], [geo_json]
                new_insert = f"INSERT INTO [dbo].[gis_layers] ([id], [layer_name], [geo_json], [updated_at], [group_type], [color]) VALUES ({id_val}, {layer_name}, {geo_json}, {updated_at}, {group_type}, {color});"
                output_lines.append(new_insert)
                inserts_count += 1

output_lines.append("GO")
output_lines.append("SET IDENTITY_INSERT [dbo].[gis_layers] OFF;")
output_lines.append("GO")

with open(outputFile, "w", encoding="utf-8") as f:
    f.write("\n".join(output_lines))

print(f"Created {outputFile} with {inserts_count} insert statements.")
