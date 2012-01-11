<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl"
>
  <xsl:output method="html" indent="yes"
  doctype-system="http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"
  doctype-public="-//W3C//DTD XHTML 1.0 Transitional//EN" />

  <xsl:template match="/">


    
    <html> 
      
      <body>
        <h1>HHG Foto Archief</h1>

        <h3>
          <xsl:text>Statistieken per </xsl:text>
        <xsl:text> </xsl:text> <xsl:call-template name="DetermineDate">
          <xsl:with-param name="DateTimeVal" select="Archive/CreationDate"/>
        </xsl:call-template>
        
        </h3>
        <table>
          <tr>
            <td>Jaren: </td>
            <td>
              <xsl:value-of select="Archive/YearCount"/>
            </td>
          </tr>

          <tr>
            <td>Activiteiten: </td>
            <td>
              <xsl:value-of select="Archive/ActivityCount"/>
            </td>
          </tr>

          <tr>
            <td>Albums: </td>
            <td>
              <xsl:value-of select="Archive/AlbumCount"/>
            </td>
          </tr>

          <tr>
            <td>Foto's: </td>
            <td>
              <xsl:value-of select="Archive/PictureCount"/>
            </td>
          </tr>
          
        </table>

        <h1>Overzicht:</h1>
        
        <xsl:for-each select="Archive/Years/ArchivedYear">
          <h2>
            <xsl:choose>
              <xsl:when test="@Year = '0'">
                <xsl:text>Verzamelbak:</xsl:text>
              </xsl:when>
              <xsl:otherwise>
                <xsl:value-of select="@Year"/>
              </xsl:otherwise>
            </xsl:choose>
            
          </h2>

          <xsl:for-each select ="Groups/ArchivedGroup">
            <h3>
              <u>
              <xsl:value-of select="@GroupName"/>
              </u>
            </h3>

            <xsl:for-each select="Activities/ArchivedActivity">
              <b>
                <xsl:value-of select="@ActivityName"/>
              </b>
              <xsl:text> </xsl:text> <xsl:call-template name="DetermineDate">
                <xsl:with-param name="DateTimeVal" select="@Date"/>
              </xsl:call-template>
              <xsl:text> </xsl:text>
              <xsl:if test="not(Albums/ArchivedAlbum[IsRootAlbum = 'true'])">
                <br/>
              </xsl:if>
              
              <xsl:for-each select="Albums/ArchivedAlbum[IsRootAlbum = 'true']">
                <i>(<xsl:value-of select="PictureCount"/> foto's) </i><br/>
              </xsl:for-each>
              <xsl:for-each select="Albums/ArchivedAlbum[IsRootAlbum = 'false']">
                &#8594;  SubAlbum: <xsl:value-of select="@AlbumName"/>
                <i> (<xsl:value-of select="PictureCount"/> foto's)  </i><br/>
              </xsl:for-each>
             

            </xsl:for-each>

          </xsl:for-each>
          
          
          <br/>
          </xsl:for-each>
      </body>
    </html>
  </xsl:template>


  <xsl:template name="DetermineDate">
    <xsl:param name="DateTimeVal" />
    <xsl:choose>
      <xsl:when test="$DateTimeVal = '0001-01-01T00:00:00'">
        
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="FormatDate">
         <xsl:with-param name="DateTime" select="$DateTimeVal"/>
        </xsl:call-template>
      </xsl:otherwise>
    </xsl:choose>

  </xsl:template>
  
  

  <xsl:template name="FormatDate">

    <xsl:param name="DateTime" />
    <xsl:variable name="date">
      <xsl:value-of select="substring-before($DateTime,'T')" />
    </xsl:variable>

    <xsl:if test="string-length($date) != 10">
      <xsl:value-of select="$DateTime"/>
    </xsl:if>
    <xsl:if test="string-length($date) = 10">
      <xsl:value-of select="$date"/>
    </xsl:if>
  </xsl:template>

</xsl:stylesheet>
